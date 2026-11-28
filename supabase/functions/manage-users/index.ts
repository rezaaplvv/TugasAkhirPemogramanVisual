// =============================================================================
// SUPABASE EDGE FUNCTION: manage-users
// Deploy di: Supabase Dashboard -> Edge Functions -> Deploy a new function
// Nama fungsi: manage-users
// Catatan: Matikan toggle "Verify JWT with legacy secret" di pengaturan fungsi,
// karena fungsi ini sudah memverifikasi JWT secara langsung ke Supabase Auth.
// =============================================================================

import { createClient } from "npm:@supabase/supabase-js@2";

const corsHeaders = {
  "Access-Control-Allow-Origin": "*",
  "Access-Control-Allow-Headers": "authorization, x-client-info, apikey, content-type",
};

Deno.serve(async (req: Request) => {
  if (req.method === "OPTIONS") {
    return new Response("ok", { headers: corsHeaders });
  }

  try {
    const supabaseUrl = Deno.env.get("SUPABASE_URL") ?? "";
    const serviceRoleKey = Deno.env.get("SUPABASE_SERVICE_ROLE_KEY") ?? "";
    if (!supabaseUrl || !serviceRoleKey) {
      return new Response(
        JSON.stringify({ error: "Konfigurasi environment server Supabase belum lengkap." }),
        { status: 500, headers: { ...corsHeaders, "Content-Type": "application/json" } }
      );
    }

    const authHeader = req.headers.get("Authorization") ?? "";
    const token = authHeader.replace(/^Bearer\s+/i, "").trim();
    if (!token) {
      return new Response(
        JSON.stringify({ error: "Token autentikasi tidak ditemukan." }),
        { status: 401, headers: { ...corsHeaders, "Content-Type": "application/json" } }
      );
    }

    const supabaseAdmin = createClient(supabaseUrl, serviceRoleKey, {
      auth: { autoRefreshToken: false, persistSession: false },
    });

    // 1. Verifikasi JWT pemanggil langsung ke Supabase Auth
    const { data: authData, error: authErr } = await supabaseAdmin.auth.getUser(token);
    if (authErr || !authData?.user) {
      return new Response(
        JSON.stringify({ error: "Sesi login tidak valid atau telah berakhir." }),
        { status: 401, headers: { ...corsHeaders, "Content-Type": "application/json" } }
      );
    }

    // 2. Pastikan pemanggil adalah Admin aktif di tabel public.users
    const { data: callerProfile, error: profileErr } = await supabaseAdmin
      .from("users")
      .select("user_id, role, is_active")
      .eq("auth_user_id", authData.user.id)
      .single();

    if (profileErr || !callerProfile || !callerProfile.is_active || callerProfile.role !== "Admin") {
      return new Response(
        JSON.stringify({ error: "Akses ditolak: hanya Admin aktif yang dapat mengelola akun pengguna." }),
        { status: 403, headers: { ...corsHeaders, "Content-Type": "application/json" } }
      );
    }

    const body = await req.json();
    const action = String(body.action ?? "").trim();

    if (action === "create_user") {
      const username = String(body.username ?? "").trim();
      const emailInput = String(body.email ?? "").trim().toLowerCase();
      const email = emailInput.includes("@") ? emailInput : `${username.toLowerCase()}@rentflow.com`;
      const password = String(body.password ?? "");
      const fullName = String(body.full_name ?? "").trim();
      // Sistem hanya mengizinkan 1 Admin utama; semua akun baru dari aplikasi wajib ber-role Petugas
      const role = "Petugas";
      const isActive = Boolean(body.is_active ?? true);

      if (!username || !fullName || password.length < 6) {
        return new Response(
          JSON.stringify({ error: "Username, nama lengkap, dan password (minimal 6 karakter) wajib diisi." }),
          { status: 400, headers: { ...corsHeaders, "Content-Type": "application/json" } }
        );
      }

      // Cek duplikasi username/email di public.users
      const { data: dupUser } = await supabaseAdmin
        .from("users")
        .select("user_id")
        .or(`username.ilike.${username},email.ilike.${email}`)
        .limit(1);

      if (dupUser && dupUser.length > 0) {
        return new Response(
          JSON.stringify({ error: "Username atau email tersebut sudah terdaftar pada akun lain." }),
          { status: 409, headers: { ...corsHeaders, "Content-Type": "application/json" } }
        );
      }

      const { data: createdAuth, error: createErr } = await supabaseAdmin.auth.admin.createUser({
        email,
        password,
        email_confirm: true,
        user_metadata: {
          username,
          full_name: fullName,
          role,
          is_active: isActive,
          created_by_admin: true,
        },
      });

      if (createErr || !createdAuth?.user) {
        return new Response(
          JSON.stringify({ error: createErr?.message ?? "Gagal membuat akun di Supabase Auth." }),
          { status: 400, headers: { ...corsHeaders, "Content-Type": "application/json" } }
        );
      }

      // Pastikan baris public.users tersinkron lengkap
      await supabaseAdmin
        .from("users")
        .upsert(
          {
            auth_user_id: createdAuth.user.id,
            email,
            username,
            password_hash: "SUPABASE_AUTH",
            full_name: fullName,
            role,
            is_active: isActive,
          },
          { onConflict: "auth_user_id" }
        );

      return new Response(
        JSON.stringify({ success: true, auth_user_id: createdAuth.user.id, email }),
        { status: 200, headers: { ...corsHeaders, "Content-Type": "application/json" } }
      );
    }

    if (action === "update_user") {
      const userId = Number(body.user_id ?? 0);
      const username = String(body.username ?? "").trim();
      const emailInput = String(body.email ?? "").trim().toLowerCase();
      const email = emailInput.includes("@") ? emailInput : `${username.toLowerCase()}@rentflow.com`;
      const password = String(body.password ?? "");
      const fullName = String(body.full_name ?? "").trim();
      // Sistem hanya mengizinkan 1 Admin utama; semua akun baru dari aplikasi wajib ber-role Petugas
      const role = "Petugas";
      const isActive = Boolean(body.is_active ?? true);

      if (userId <= 0 || !username || !fullName) {
        return new Response(
          JSON.stringify({ error: "Data pengguna tidak lengkap." }),
          { status: 400, headers: { ...corsHeaders, "Content-Type": "application/json" } }
        );
      }

      if (userId === callerProfile.user_id && !isActive) {
        return new Response(
          JSON.stringify({ error: "Anda tidak dapat menonaktifkan akun yang sedang digunakan saat ini." }),
          { status: 400, headers: { ...corsHeaders, "Content-Type": "application/json" } }
        );
      }

      const { data: targetRow, error: targetErr } = await supabaseAdmin
        .from("users")
        .select("user_id, auth_user_id, email, role")
        .eq("user_id", userId)
        .single();

      if (targetErr || !targetRow) {
        return new Response(
          JSON.stringify({ error: "Akun pengguna tidak ditemukan." }),
          { status: 404, headers: { ...corsHeaders, "Content-Type": "application/json" } }
        );
      }

      const isTargetAdmin = String(targetRow.role ?? "").toLowerCase() === "admin";
      const finalRole = isTargetAdmin ? "Admin" : "Petugas";
      const finalActive = isTargetAdmin ? true : isActive;

      // Cek duplikasi username di user lain
      const { data: dupCheck } = await supabaseAdmin
        .from("users")
        .select("user_id")
        .ilike("username", username)
        .neq("user_id", userId)
        .limit(1);

      if (dupCheck && dupCheck.length > 0) {
        return new Response(
          JSON.stringify({ error: "Username sudah digunakan oleh akun lain." }),
          { status: 409, headers: { ...corsHeaders, "Content-Type": "application/json" } }
        );
      }

      let authUid = targetRow.auth_user_id as string | null;

      if (authUid) {
        const updatePayload: Record<string, unknown> = {
          email,
          email_confirm: true,
          user_metadata: { username, full_name: fullName, role: finalRole, is_active: finalActive },
        };
        if (password.trim().length > 0) {
          if (password.length < 6) {
            return new Response(
              JSON.stringify({ error: "Password baru minimal 6 karakter." }),
              { status: 400, headers: { ...corsHeaders, "Content-Type": "application/json" } }
            );
          }
          updatePayload.password = password;
        }
        const { error: updAuthErr } = await supabaseAdmin.auth.admin.updateUserById(authUid, updatePayload);
        if (updAuthErr) {
          return new Response(
            JSON.stringify({ error: updAuthErr.message }),
            { status: 400, headers: { ...corsHeaders, "Content-Type": "application/json" } }
          );
        }
      } else if (password.trim().length >= 6) {
        // Jika baris lama belum punya akun di auth.users dan Admin mengisi password baru, buatkan akun Auth-nya otomatis
        const { data: createdAuth, error: createAuthErr } = await supabaseAdmin.auth.admin.createUser({
          email,
          password,
          email_confirm: true,
          user_metadata: {
            username,
            full_name: fullName,
            role: finalRole,
            is_active: finalActive,
            created_by_admin: true,
            target_user_id: userId,
          },
        });
        if (createAuthErr) {
          return new Response(
            JSON.stringify({ error: createAuthErr.message }),
            { status: 400, headers: { ...corsHeaders, "Content-Type": "application/json" } }
          );
        }
        if (createdAuth?.user) {
          authUid = createdAuth.user.id;
          // Hapus baris duplikat jika trigger sempat menyisipkan baris terpisah sebelum target_user_id diproses
          await supabaseAdmin
            .from("users")
            .delete()
            .eq("auth_user_id", authUid)
            .neq("user_id", userId);
        }
      }

      const { error: updDbErr } = await supabaseAdmin
        .from("users")
        .update({
          auth_user_id: authUid,
          email,
          username,
          full_name: fullName,
          role: finalRole,
          is_active: finalActive,
        })
        .eq("user_id", userId);

      if (updDbErr) {
        return new Response(
          JSON.stringify({ error: updDbErr.message }),
          { status: 400, headers: { ...corsHeaders, "Content-Type": "application/json" } }
        );
      }

      return new Response(
        JSON.stringify({ success: true, auth_user_id: authUid, email }),
        { status: 200, headers: { ...corsHeaders, "Content-Type": "application/json" } }
      );
    }

    return new Response(
      JSON.stringify({ error: `Aksi '${action}' tidak dikenali.` }),
      { status: 400, headers: { ...corsHeaders, "Content-Type": "application/json" } }
    );
  } catch (err) {
    return new Response(
      JSON.stringify({ error: err instanceof Error ? err.message : "Terjadi kesalahan internal server." }),
      { status: 500, headers: { ...corsHeaders, "Content-Type": "application/json" } }
    );
  }
});

