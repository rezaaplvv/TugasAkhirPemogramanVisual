-- =============================================================================
-- RENTFLOW - SKRIP KEAMANAN SUPABASE (AUTH + RLS + RPC + CRM ZERO SENSITIVE ID)
-- Jalankan skrip ini di: Supabase Dashboard -> SQL Editor -> New query -> Run
-- =============================================================================

BEGIN;

-- -----------------------------------------------------------------------------
-- 1. PENYESUAIAN SKEMA TABEL & INTEGRASI SUPABASE AUTH
-- -----------------------------------------------------------------------------
ALTER TABLE public.users ADD COLUMN IF NOT EXISTS auth_user_id UUID UNIQUE;
ALTER TABLE public.users ADD COLUMN IF NOT EXISTS email VARCHAR(150);
ALTER TABLE public.users ALTER COLUMN password_hash SET DEFAULT 'SUPABASE_AUTH';
ALTER TABLE public.users ALTER COLUMN password_hash DROP NOT NULL;

-- Zero Sensitive ID Storage pada public.customers (tidak menyimpan NIK maupun foto KTP/SIM)
ALTER TABLE public.customers ALTER COLUMN identity_number DROP NOT NULL;
ALTER TABLE public.customers ALTER COLUMN id_card_base64 DROP NOT NULL;

DO $$
DECLARE
    r RECORD;
BEGIN
    FOR r IN
        SELECT con.conname
        FROM pg_constraint con
        INNER JOIN pg_class rel ON rel.oid = con.conrelid
        INNER JOIN pg_namespace nsp ON nsp.oid = rel.relnamespace
        WHERE nsp.nspname = 'public'
          AND rel.relname = 'customers'
          AND con.contype = 'u'
          AND pg_get_constraintdef(con.oid) ILIKE '%identity_number%'
    LOOP
        EXECUTE format('ALTER TABLE public.customers DROP CONSTRAINT IF EXISTS %I', r.conname);
    END LOOP;
END $$;

UPDATE public.customers
SET identity_number = NULL,
    id_card_base64 = NULL
WHERE identity_number IS NOT NULL OR id_card_base64 IS NOT NULL;

CREATE TABLE IF NOT EXISTS public.drivers (
    driver_id SERIAL PRIMARY KEY,
    full_name VARCHAR(120) NOT NULL,
    phone_number VARCHAR(30) NOT NULL,
    license_number VARCHAR(50) NOT NULL,
    daily_rate NUMERIC(12,2) NOT NULL DEFAULT 0,
    status VARCHAR(20) NOT NULL DEFAULT 'Available',
    notes TEXT,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE IF NOT EXISTS public.promos (
    promo_id SERIAL PRIMARY KEY,
    promo_code VARCHAR(40) NOT NULL UNIQUE,
    title VARCHAR(120) NOT NULL,
    discount_type VARCHAR(20) NOT NULL DEFAULT 'Nominal',
    discount_value NUMERIC(12,2) NOT NULL DEFAULT 0,
    min_duration_days INT NOT NULL DEFAULT 1,
    valid_from DATE NOT NULL,
    valid_until DATE NOT NULL,
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    notes TEXT,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

ALTER TABLE public.rentals ADD COLUMN IF NOT EXISTS driver_id INT NULL REFERENCES public.drivers(driver_id) ON DELETE SET NULL;
ALTER TABLE public.rentals ADD COLUMN IF NOT EXISTS driver_fee_per_day NUMERIC(12,2) NOT NULL DEFAULT 0;
ALTER TABLE public.rentals ADD COLUMN IF NOT EXISTS promo_code VARCHAR(40) NULL;
ALTER TABLE public.rentals ADD COLUMN IF NOT EXISTS discount_amount NUMERIC(12,2) NOT NULL DEFAULT 0;
ALTER TABLE public.rentals ADD COLUMN IF NOT EXISTS collateral_type VARCHAR(100) NOT NULL DEFAULT 'KTP Asli (Dititipkan di Toko)';

-- Isi data awal sopir & promo jika tabel masih kosong
INSERT INTO public.drivers (full_name, phone_number, license_number, daily_rate, status, notes)
SELECT 'Ahmad Fauzi', '081264102211', 'SIM-A 89012451', 150000, 'Available', 'Rute dalam kota & bandara'
WHERE NOT EXISTS (SELECT 1 FROM public.drivers);

INSERT INTO public.promos (promo_code, title, discount_type, discount_value, min_duration_days, valid_from, valid_until, is_active, notes)
SELECT 'HEMAT10', 'Diskon 10% Sewa Minimal 2 Hari', 'Persen', 10, 2, CURRENT_DATE - 7, CURRENT_DATE + 90, TRUE, 'Berlaku untuk semua unit minimal 2 hari sewa'
WHERE NOT EXISTS (SELECT 1 FROM public.promos WHERE UPPER(promo_code) = 'HEMAT10');

INSERT INTO public.promos (promo_code, title, discount_type, discount_value, min_duration_days, valid_from, valid_until, is_active, notes)
SELECT 'POTONG50', 'Potongan Langsung Rp 50.000', 'Nominal', 50000, 1, CURRENT_DATE - 7, CURRENT_DATE + 90, TRUE, 'Potongan langsung tanpa minimal durasi'
WHERE NOT EXISTS (SELECT 1 FROM public.promos WHERE UPPER(promo_code) = 'POTONG50');

-- Pastikan baris Admin utama siap ditautkan ke admin@rentflow.com
DO $$
DECLARE
    v_admin_user_id INT;
    v_auth_id UUID;
BEGIN
    SELECT user_id INTO v_admin_user_id
    FROM public.users
    WHERE LOWER(username) = 'admin' OR role = 'Admin'
    ORDER BY CASE WHEN LOWER(username) = 'admin' THEN 0 ELSE 1 END, user_id ASC
    LIMIT 1;

    IF v_admin_user_id IS NULL THEN
        INSERT INTO public.users (username, password_hash, full_name, role, is_active, email)
        VALUES ('admin', 'SUPABASE_AUTH', 'Administrator', 'Admin', TRUE, 'admin@rentflow.com')
        RETURNING user_id INTO v_admin_user_id;
    ELSE
        UPDATE public.users
        SET email = COALESCE(NULLIF(TRIM(email), ''), 'admin@rentflow.com'),
            role = 'Admin',
            is_active = TRUE
        WHERE user_id = v_admin_user_id;
    END IF;

    -- Jika akun admin@rentflow.com sudah dibuat di Authentication -> Users, langsung tautkan
    SELECT id INTO v_auth_id
    FROM auth.users
    WHERE LOWER(email) = 'admin@rentflow.com'
    LIMIT 1;

    IF v_auth_id IS NOT NULL THEN
        UPDATE public.users
        SET auth_user_id = v_auth_id,
            email = 'admin@rentflow.com',
            role = 'Admin',
            is_active = TRUE
        WHERE user_id = v_admin_user_id;
    END IF;
END $$;

-- -----------------------------------------------------------------------------
-- 2. TRIGGER OTOMATIS SINKRONISASI auth.users -> public.users
-- -----------------------------------------------------------------------------
CREATE OR REPLACE FUNCTION public.fn_handle_auth_user_created()
RETURNS TRIGGER
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_email TEXT := LOWER(TRIM(COALESCE(NEW.email, '')));
    v_username TEXT := TRIM(COALESCE(NEW.raw_user_meta_data->>'username', ''));
    v_full_name TEXT := TRIM(COALESCE(NEW.raw_user_meta_data->>'full_name', ''));
    v_role TEXT := TRIM(COALESCE(NEW.raw_user_meta_data->>'role', 'Petugas'));
    v_by_admin BOOLEAN := COALESCE((NEW.raw_user_meta_data->>'created_by_admin')::BOOLEAN, FALSE);
    v_is_active BOOLEAN := COALESCE((NEW.raw_user_meta_data->>'is_active')::BOOLEAN, FALSE);
    v_target_uid INT := NULLIF(TRIM(COALESCE(NEW.raw_user_meta_data->>'target_user_id', '')), '')::INT;
    v_existing_id INT;
BEGIN
    IF v_username = '' THEN
        v_username := SPLIT_PART(v_email, '@', 1);
    END IF;
    IF v_full_name = '' THEN
        v_full_name := INITCAP(REPLACE(v_username, '.', ' '));
    END IF;
    IF v_role NOT IN ('Admin', 'Petugas') THEN
        v_role := 'Petugas';
    END IF;

    IF v_email = 'admin@rentflow.com' THEN
        v_role := 'Admin';
        v_is_active := TRUE;
    ELSIF NOT v_by_admin THEN
        -- Jika didaftarkan langsung dari Dashboard Authentication -> Users, aktifkan sebagai sesuai role/default Petugas
        v_is_active := TRUE;
    END IF;

    IF v_target_uid IS NOT NULL AND EXISTS (SELECT 1 FROM public.users WHERE user_id = v_target_uid) THEN
        v_existing_id := v_target_uid;
    ELSE
        SELECT user_id INTO v_existing_id
        FROM public.users
        WHERE auth_user_id = NEW.id
           OR (v_email <> '' AND LOWER(COALESCE(email, '')) = v_email)
           OR LOWER(username) = LOWER(v_username)
        ORDER BY CASE WHEN auth_user_id = NEW.id THEN 0 WHEN LOWER(COALESCE(email, '')) = v_email THEN 1 ELSE 2 END, user_id ASC
        LIMIT 1;
    END IF;

    IF v_existing_id IS NOT NULL THEN
        UPDATE public.users
        SET auth_user_id = NEW.id,
            email = CASE WHEN v_email <> '' THEN v_email ELSE email END,
            full_name = COALESCE(NULLIF(v_full_name, ''), full_name),
            role = CASE WHEN v_email = 'admin@rentflow.com' THEN 'Admin' WHEN v_by_admin THEN v_role ELSE role END,
            is_active = CASE WHEN v_email = 'admin@rentflow.com' THEN TRUE WHEN v_by_admin THEN v_is_active ELSE is_active END
        WHERE user_id = v_existing_id;
    ELSE
        -- Pastikan username unik
        IF EXISTS (SELECT 1 FROM public.users WHERE LOWER(username) = LOWER(v_username)) THEN
            v_username := v_username || '_' || SUBSTRING(NEW.id::TEXT FROM 1 FOR 4);
        END IF;

        INSERT INTO public.users (auth_user_id, email, username, password_hash, full_name, role, is_active)
        VALUES (NEW.id, v_email, v_username, 'SUPABASE_AUTH', v_full_name, v_role, v_is_active);
    END IF;

    RETURN NEW;
END;
$$;

DROP TRIGGER IF EXISTS trg_on_auth_user_created ON auth.users;
CREATE TRIGGER trg_on_auth_user_created
AFTER INSERT ON auth.users
FOR EACH ROW EXECUTE FUNCTION public.fn_handle_auth_user_created();

-- -----------------------------------------------------------------------------
-- 3. FUNGSI HELPER OTORISASI & PRIVASI PELANGGAN
-- -----------------------------------------------------------------------------
CREATE OR REPLACE FUNCTION public.fn_current_user_id()
RETURNS INT
LANGUAGE sql
STABLE
SECURITY DEFINER
SET search_path = public
AS $$
    SELECT user_id
    FROM public.users
    WHERE auth_user_id = auth.uid()
      AND is_active = TRUE
    LIMIT 1;
$$;

CREATE OR REPLACE FUNCTION public.fn_current_user_role()
RETURNS TEXT
LANGUAGE sql
STABLE
SECURITY DEFINER
SET search_path = public
AS $$
    SELECT role
    FROM public.users
    WHERE auth_user_id = auth.uid()
      AND is_active = TRUE
    LIMIT 1;
$$;

CREATE OR REPLACE FUNCTION public.fn_is_active_user()
RETURNS BOOLEAN
LANGUAGE sql
STABLE
SECURITY DEFINER
SET search_path = public
AS $$
    SELECT EXISTS (
        SELECT 1
        FROM public.users
        WHERE auth_user_id = auth.uid()
          AND is_active = TRUE
    );
$$;

CREATE OR REPLACE FUNCTION public.fn_is_admin()
RETURNS BOOLEAN
LANGUAGE sql
STABLE
SECURITY DEFINER
SET search_path = public
AS $$
    SELECT EXISTS (
        SELECT 1
        FROM public.users
        WHERE auth_user_id = auth.uid()
          AND is_active = TRUE
          AND LOWER(role) = 'admin'
    );
$$;

CREATE OR REPLACE FUNCTION public.fn_require_active_user()
RETURNS INT
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_uid INT;
BEGIN
    v_uid := public.fn_current_user_id();
    IF v_uid IS NULL THEN
        RAISE EXCEPTION 'Akses ditolak: sesi login tidak valid atau akun telah dinonaktifkan.';
    END IF;
    RETURN v_uid;
END;
$$;

CREATE OR REPLACE FUNCTION public.fn_require_admin()
RETURNS INT
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_uid INT;
BEGIN
    v_uid := public.fn_require_active_user();
    IF NOT public.fn_is_admin() THEN
        RAISE EXCEPTION 'Akses ditolak: fitur ini hanya dapat diakses oleh Admin.';
    END IF;
    RETURN v_uid;
END;
$$;

-- Helper sinkronisasi status sopir
CREATE OR REPLACE FUNCTION public.fn_sinkronkan_status_sopir(p_driver_id INT)
RETURNS VOID
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_status TEXT;
    v_aktif INT;
BEGIN
    IF p_driver_id IS NULL OR p_driver_id <= 0 THEN
        RETURN;
    END IF;

    SELECT status INTO v_status FROM public.drivers WHERE driver_id = p_driver_id LIMIT 1;
    IF LOWER(COALESCE(v_status, '')) = 'inactive' THEN
        RETURN;
    END IF;

    SELECT COUNT(*)::INT INTO v_aktif
    FROM public.rentals
    WHERE driver_id = p_driver_id AND status = 'Active';

    UPDATE public.drivers
    SET status = CASE WHEN v_aktif > 0 THEN 'On Duty' ELSE 'Available' END
    WHERE driver_id = p_driver_id;
END;
$$;

-- Helper sinkronisasi status kendaraan agar akurat saat multi-booking, batal, kembali, dan servis
CREATE OR REPLACE FUNCTION public.fn_sinkronkan_status_kendaraan(p_vehicle_id INT)
RETURNS VOID
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_ada_servis BOOLEAN := FALSE;
    v_ada_active BOOLEAN := FALSE;
    v_ada_reserved BOOLEAN := FALSE;
    v_status_baru TEXT := 'Available';
BEGIN
    IF p_vehicle_id IS NULL OR p_vehicle_id <= 0 THEN
        RETURN;
    END IF;

    SELECT EXISTS (
        SELECT 1
        FROM public.operational_expenses
        WHERE vehicle_id = p_vehicle_id
          AND LOWER(COALESCE(expense_category, '')) = 'servis kendaraan'
          AND LOWER(COALESCE(maintenance_status, '')) = 'dalam proses'
    ) INTO v_ada_servis;

    IF v_ada_servis THEN
        v_status_baru := 'Maintenance';
    ELSE
        SELECT EXISTS (
            SELECT 1 FROM public.rentals WHERE vehicle_id = p_vehicle_id AND status = 'Active'
        ) INTO v_ada_active;

        IF v_ada_active THEN
            v_status_baru := 'Rented';
        ELSE
            SELECT EXISTS (
                SELECT 1 FROM public.rentals WHERE vehicle_id = p_vehicle_id AND status = 'Reserved'
            ) INTO v_ada_reserved;

            IF v_ada_reserved THEN
                v_status_baru := 'Reserved';
            ELSE
                v_status_baru := 'Available';
            END IF;
        END IF;
    END IF;

    UPDATE public.vehicles
    SET status = v_status_baru
    WHERE vehicle_id = p_vehicle_id;
END;
$$;

-- Hapus fungsi lama redaksi privasi pelanggan jika pernah dibuat sebelumnya
DROP FUNCTION IF EXISTS public.fn_redaksi_privasi_pelanggan(INT);

-- -----------------------------------------------------------------------------
-- 4. AKTIFKAN ROW LEVEL SECURITY (RLS) & REVOKE AKSES ANON DI SEMUA 9 TABEL
-- -----------------------------------------------------------------------------
ALTER TABLE public.users ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.vehicles ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.customers ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.drivers ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.promos ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.rentals ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.payments ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.returns ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.operational_expenses ENABLE ROW LEVEL SECURITY;

REVOKE ALL ON public.users FROM public, anon, authenticated;
REVOKE ALL ON public.vehicles FROM public, anon, authenticated;
REVOKE ALL ON public.customers FROM public, anon, authenticated;
REVOKE ALL ON public.drivers FROM public, anon, authenticated;
REVOKE ALL ON public.promos FROM public, anon, authenticated;
REVOKE ALL ON public.rentals FROM public, anon, authenticated;
REVOKE ALL ON public.payments FROM public, anon, authenticated;
REVOKE ALL ON public.returns FROM public, anon, authenticated;
REVOKE ALL ON public.operational_expenses FROM public, anon, authenticated;
REVOKE ALL ON ALL SEQUENCES IN SCHEMA public FROM public, anon, authenticated;

-- Grant minimum pada role authenticated (tetap disaring oleh Policy RLS di bawah)
GRANT SELECT, INSERT, UPDATE, DELETE ON public.users TO authenticated;
GRANT SELECT, INSERT, UPDATE, DELETE ON public.vehicles TO authenticated;
GRANT SELECT, INSERT, UPDATE, DELETE ON public.customers TO authenticated;
GRANT SELECT, INSERT, UPDATE, DELETE ON public.drivers TO authenticated;
GRANT SELECT, INSERT, UPDATE, DELETE ON public.promos TO authenticated;
GRANT SELECT, INSERT, UPDATE, DELETE ON public.rentals TO authenticated;
GRANT SELECT, INSERT, UPDATE, DELETE ON public.payments TO authenticated;
GRANT SELECT, INSERT, UPDATE, DELETE ON public.returns TO authenticated;
GRANT SELECT, INSERT, UPDATE, DELETE ON public.operational_expenses TO authenticated;
GRANT USAGE, SELECT ON ALL SEQUENCES IN SCHEMA public TO authenticated;

-- Hapus policy lama jika ada agar idempoten
DROP POLICY IF EXISTS "users_select_policy" ON public.users;
DROP POLICY IF EXISTS "users_admin_write_policy" ON public.users;
DROP POLICY IF EXISTS "vehicles_select_policy" ON public.vehicles;
DROP POLICY IF EXISTS "vehicles_admin_write_policy" ON public.vehicles;
DROP POLICY IF EXISTS "customers_select_policy" ON public.customers;
DROP POLICY IF EXISTS "customers_insert_policy" ON public.customers;
DROP POLICY IF EXISTS "customers_update_policy" ON public.customers;
DROP POLICY IF EXISTS "customers_delete_policy" ON public.customers;
DROP POLICY IF EXISTS "drivers_select_policy" ON public.drivers;
DROP POLICY IF EXISTS "drivers_admin_write_policy" ON public.drivers;
DROP POLICY IF EXISTS "promos_select_policy" ON public.promos;
DROP POLICY IF EXISTS "promos_admin_write_policy" ON public.promos;
DROP POLICY IF EXISTS "rentals_select_policy" ON public.rentals;
DROP POLICY IF EXISTS "rentals_insert_policy" ON public.rentals;
DROP POLICY IF EXISTS "rentals_update_policy" ON public.rentals;
DROP POLICY IF EXISTS "rentals_delete_policy" ON public.rentals;
DROP POLICY IF EXISTS "payments_select_policy" ON public.payments;
DROP POLICY IF EXISTS "payments_insert_policy" ON public.payments;
DROP POLICY IF EXISTS "payments_admin_write_policy" ON public.payments;
DROP POLICY IF EXISTS "returns_select_policy" ON public.returns;
DROP POLICY IF EXISTS "returns_insert_policy" ON public.returns;
DROP POLICY IF EXISTS "returns_admin_write_policy" ON public.returns;
DROP POLICY IF EXISTS "operational_select_policy" ON public.operational_expenses;
DROP POLICY IF EXISTS "operational_insert_policy" ON public.operational_expenses;
DROP POLICY IF EXISTS "operational_update_policy" ON public.operational_expenses;
DROP POLICY IF EXISTS "operational_delete_policy" ON public.operational_expenses;

-- Policy Tabel users
CREATE POLICY "users_select_policy" ON public.users
    FOR SELECT TO authenticated
    USING (public.fn_is_admin() OR auth_user_id = (SELECT auth.uid()));

CREATE POLICY "users_admin_write_policy" ON public.users
    FOR ALL TO authenticated
    USING (public.fn_is_admin())
    WITH CHECK (public.fn_is_admin());

-- Policy Tabel vehicles
CREATE POLICY "vehicles_select_policy" ON public.vehicles
    FOR SELECT TO authenticated
    USING (public.fn_is_active_user());

CREATE POLICY "vehicles_admin_write_policy" ON public.vehicles
    FOR ALL TO authenticated
    USING (public.fn_is_admin())
    WITH CHECK (public.fn_is_admin());

-- Policy Tabel customers
CREATE POLICY "customers_select_policy" ON public.customers
    FOR SELECT TO authenticated
    USING (public.fn_is_active_user());

CREATE POLICY "customers_insert_policy" ON public.customers
    FOR INSERT TO authenticated
    WITH CHECK (public.fn_is_active_user());

CREATE POLICY "customers_update_policy" ON public.customers
    FOR UPDATE TO authenticated
    USING (public.fn_is_active_user())
    WITH CHECK (public.fn_is_active_user());

CREATE POLICY "customers_delete_policy" ON public.customers
    FOR DELETE TO authenticated
    USING (public.fn_is_admin());

-- Policy Tabel drivers
CREATE POLICY "drivers_select_policy" ON public.drivers
    FOR SELECT TO authenticated
    USING (public.fn_is_active_user());

CREATE POLICY "drivers_admin_write_policy" ON public.drivers
    FOR ALL TO authenticated
    USING (public.fn_is_admin())
    WITH CHECK (public.fn_is_admin());

-- Policy Tabel promos
CREATE POLICY "promos_select_policy" ON public.promos
    FOR SELECT TO authenticated
    USING (public.fn_is_active_user());

CREATE POLICY "promos_admin_write_policy" ON public.promos
    FOR ALL TO authenticated
    USING (public.fn_is_admin())
    WITH CHECK (public.fn_is_admin());

-- Policy Tabel rentals
CREATE POLICY "rentals_select_policy" ON public.rentals
    FOR SELECT TO authenticated
    USING (public.fn_is_active_user());

CREATE POLICY "rentals_insert_policy" ON public.rentals
    FOR INSERT TO authenticated
    WITH CHECK (public.fn_is_active_user());

CREATE POLICY "rentals_update_policy" ON public.rentals
    FOR UPDATE TO authenticated
    USING (public.fn_is_active_user())
    WITH CHECK (public.fn_is_active_user());

CREATE POLICY "rentals_delete_policy" ON public.rentals
    FOR DELETE TO authenticated
    USING (public.fn_is_admin());

-- Policy Tabel payments
CREATE POLICY "payments_select_policy" ON public.payments
    FOR SELECT TO authenticated
    USING (public.fn_is_active_user());

CREATE POLICY "payments_insert_policy" ON public.payments
    FOR INSERT TO authenticated
    WITH CHECK (public.fn_is_active_user());

CREATE POLICY "payments_admin_write_policy" ON public.payments
    FOR DELETE TO authenticated
    USING (public.fn_is_admin());

-- Policy Tabel returns
CREATE POLICY "returns_select_policy" ON public.returns
    FOR SELECT TO authenticated
    USING (public.fn_is_active_user());

CREATE POLICY "returns_insert_policy" ON public.returns
    FOR INSERT TO authenticated
    WITH CHECK (public.fn_is_active_user());

CREATE POLICY "returns_admin_write_policy" ON public.returns
    FOR DELETE TO authenticated
    USING (public.fn_is_admin());

-- Policy Tabel operational_expenses (Petugas hanya boleh akses kategori 'Servis Kendaraan')
CREATE POLICY "operational_select_policy" ON public.operational_expenses
    FOR SELECT TO authenticated
    USING (public.fn_is_admin() OR (public.fn_is_active_user() AND expense_category = 'Servis Kendaraan'));

CREATE POLICY "operational_insert_policy" ON public.operational_expenses
    FOR INSERT TO authenticated
    WITH CHECK (public.fn_is_admin() OR (public.fn_is_active_user() AND expense_category = 'Servis Kendaraan'));

CREATE POLICY "operational_update_policy" ON public.operational_expenses
    FOR UPDATE TO authenticated
    USING (public.fn_is_admin() OR (public.fn_is_active_user() AND expense_category = 'Servis Kendaraan'))
    WITH CHECK (public.fn_is_admin() OR (public.fn_is_active_user() AND expense_category = 'Servis Kendaraan'));

CREATE POLICY "operational_delete_policy" ON public.operational_expenses
    FOR DELETE TO authenticated
    USING (public.fn_is_admin());

-- -----------------------------------------------------------------------------
-- 5. FUNGSI RPC (DATA API /rest/v1/rpc/...)
-- -----------------------------------------------------------------------------

-- 5.1 Profil Login & Manajemen Pengguna
CREATE OR REPLACE FUNCTION public.rpc_get_profil_saya()
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_auth_uid UUID := auth.uid();
    v_auth_email TEXT;
    v_result JSONB;
BEGIN
    IF v_auth_uid IS NULL THEN
        RAISE EXCEPTION 'Sesi autentikasi tidak ditemukan.';
    END IF;

    SELECT LOWER(TRIM(email)) INTO v_auth_email
    FROM auth.users
    WHERE id = v_auth_uid
    LIMIT 1;

    -- Auto-link jika user sudah ada di public.users berdasarkan email atau admin utama
    IF NOT EXISTS (SELECT 1 FROM public.users WHERE auth_user_id = v_auth_uid) THEN
        UPDATE public.users
        SET auth_user_id = v_auth_uid,
            email = COALESCE(NULLIF(TRIM(email), ''), v_auth_email)
        WHERE user_id = (
            SELECT user_id
            FROM public.users
            WHERE (v_auth_email <> '' AND LOWER(COALESCE(email, '')) = v_auth_email)
               OR (v_auth_email = 'admin@rentflow.com' AND (LOWER(username) = 'admin' OR LOWER(role) = 'admin'))
            ORDER BY user_id ASC
            LIMIT 1
        );
    END IF;

    SELECT COALESCE(jsonb_agg(row_to_json(t)), '[]'::jsonb) INTO v_result
    FROM (
        SELECT user_id, username, COALESCE(email, v_auth_email, '') AS email, full_name, role, is_active
        FROM public.users
        WHERE auth_user_id = v_auth_uid
        LIMIT 1
    ) t;

    RETURN v_result;
END;
$$;

CREATE OR REPLACE FUNCTION public.rpc_daftar_users(p_cari TEXT DEFAULT '')
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_cari TEXT := TRIM(COALESCE(p_cari, ''));
    v_result JSONB;
BEGIN
    PERFORM public.fn_require_admin();

    SELECT COALESCE(jsonb_agg(row_to_json(t)), '[]'::jsonb) INTO v_result
    FROM (
        SELECT user_id,
               username,
               COALESCE(email, '') AS email,
               full_name,
               role,
               CASE WHEN is_active THEN 'Aktif' ELSE 'Nonaktif' END AS status_text,
               is_active,
               created_at
        FROM public.users
        WHERE v_cari = ''
           OR username ILIKE '%' || v_cari || '%'
           OR COALESCE(email, '') ILIKE '%' || v_cari || '%'
           OR full_name ILIKE '%' || v_cari || '%'
           OR role ILIKE '%' || v_cari || '%'
        ORDER BY user_id ASC
    ) t;

    RETURN v_result;
END;
$$;

CREATE OR REPLACE FUNCTION public.rpc_detail_user(p_user_id INT)
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_result JSONB;
BEGIN
    PERFORM public.fn_require_admin();

    SELECT COALESCE(jsonb_agg(row_to_json(t)), '[]'::jsonb) INTO v_result
    FROM (
        SELECT user_id, username, COALESCE(email, '') AS email, full_name, role, is_active, auth_user_id
        FROM public.users
        WHERE user_id = p_user_id
        LIMIT 1
    ) t;

    RETURN v_result;
END;
$$;

CREATE OR REPLACE FUNCTION public.rpc_toggle_status_user(p_user_id INT, p_is_active BOOLEAN)
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_admin_id INT;
    v_target_role TEXT;
BEGIN
    v_admin_id := public.fn_require_admin();

    SELECT role INTO v_target_role FROM public.users WHERE user_id = p_user_id LIMIT 1;

    IF (p_user_id = v_admin_id OR LOWER(COALESCE(v_target_role, '')) = 'admin') AND NOT COALESCE(p_is_active, FALSE) THEN
        RAISE EXCEPTION 'Akun Admin utama tidak dapat dinonaktifkan.';
    END IF;

    UPDATE public.users
    SET is_active = COALESCE(p_is_active, FALSE)
    WHERE user_id = p_user_id;

    RETURN jsonb_build_object('success', TRUE);
END;
$$;

CREATE OR REPLACE FUNCTION public.rpc_simpan_profil_user(
    p_user_id INT,
    p_auth_user_id UUID,
    p_username TEXT,
    p_email TEXT,
    p_full_name TEXT,
    p_role TEXT,
    p_is_active BOOLEAN
)
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_admin_id INT;
    v_uname TEXT := TRIM(COALESCE(p_username, ''));
    v_mail TEXT := LOWER(TRIM(COALESCE(p_email, '')));
    v_target_role TEXT;
    v_role TEXT := 'Petugas';
    v_active BOOLEAN := COALESCE(p_is_active, TRUE);
    v_id_out INT;
BEGIN
    v_admin_id := public.fn_require_admin();

    IF v_mail = '' AND v_uname <> '' THEN
        v_mail := CASE WHEN POSITION('@' IN v_uname) > 0 THEN LOWER(v_uname) ELSE LOWER(v_uname) || '@rentflow.com' END;
    END IF;

    IF COALESCE(p_user_id, 0) > 0 THEN
        SELECT role INTO v_target_role FROM public.users WHERE user_id = p_user_id LIMIT 1;
        IF LOWER(COALESCE(v_target_role, '')) = 'admin' THEN
            v_role := 'Admin';
            v_active := TRUE;
        END IF;
    END IF;

    IF EXISTS (
        SELECT 1 FROM public.users
        WHERE LOWER(username) = LOWER(v_uname)
          AND user_id <> COALESCE(p_user_id, 0)
          AND (p_auth_user_id IS NULL OR COALESCE(auth_user_id, '00000000-0000-0000-0000-000000000000'::UUID) <> p_auth_user_id)
    ) THEN
        RAISE EXCEPTION 'DUPLICATE_USERNAME:Username tersebut sudah terdaftar. Silakan gunakan username lain.';
    END IF;

    IF COALESCE(p_user_id, 0) > 0 THEN
        UPDATE public.users
        SET username = v_uname,
            email = CASE WHEN v_mail <> '' THEN v_mail ELSE email END,
            full_name = TRIM(p_full_name),
            role = v_role,
            is_active = v_active,
            auth_user_id = COALESCE(p_auth_user_id, auth_user_id)
        WHERE user_id = p_user_id
        RETURNING user_id INTO v_id_out;
    ELSE
        UPDATE public.users
        SET username = v_uname,
            email = v_mail,
            full_name = TRIM(p_full_name),
            role = 'Petugas',
            is_active = v_active
        WHERE (p_auth_user_id IS NOT NULL AND auth_user_id = p_auth_user_id)
           OR (v_mail <> '' AND LOWER(COALESCE(email, '')) = v_mail)
        RETURNING user_id INTO v_id_out;

        IF v_id_out IS NULL THEN
            INSERT INTO public.users (auth_user_id, email, username, password_hash, full_name, role, is_active)
            VALUES (p_auth_user_id, v_mail, v_uname, 'SUPABASE_AUTH', TRIM(p_full_name), 'Petugas', v_active)
            RETURNING user_id INTO v_id_out;
        END IF;
    END IF;

    RETURN jsonb_build_object('success', TRUE, 'user_id', v_id_out);
END;
$$;

-- 5.2 Dashboard
CREATE OR REPLACE FUNCTION public.rpc_dashboard_statistik()
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_is_admin BOOLEAN;
    v_awal_bulan_ini TIMESTAMP := DATE_TRUNC('month', CURRENT_DATE);
    v_awal_bulan_lalu TIMESTAMP := DATE_TRUNC('month', CURRENT_DATE) - INTERVAL '1 month';
    v_awal_bulan_depan TIMESTAMP := DATE_TRUNC('month', CURRENT_DATE) + INTERVAL '1 month';
    v_bulan_ini NUMERIC(14,2) := 0;
    v_bulan_lalu NUMERIC(14,2) := 0;
    v_result JSONB;
BEGIN
    PERFORM public.fn_require_active_user();
    v_is_admin := public.fn_is_admin();

    IF v_is_admin THEN
        SELECT COALESCE(SUM(amount) FILTER (WHERE payment_date >= v_awal_bulan_ini AND payment_date < v_awal_bulan_depan), 0),
               COALESCE(SUM(amount) FILTER (WHERE payment_date >= v_awal_bulan_lalu AND payment_date < v_awal_bulan_ini), 0)
        INTO v_bulan_ini, v_bulan_lalu
        FROM public.payments
        WHERE payment_date >= v_awal_bulan_lalu AND payment_date < v_awal_bulan_depan;
    END IF;

    SELECT COALESCE(jsonb_agg(row_to_json(t)), '[]'::jsonb) INTO v_result
    FROM (
        SELECT COUNT(*)::INT AS total_unit,
               COUNT(*) FILTER (WHERE status = 'Available')::INT AS tersedia,
               COUNT(*) FILTER (WHERE status = 'Rented')::INT AS disewa,
               COUNT(*) FILTER (WHERE status = 'Maintenance')::INT AS perawatan,
               v_bulan_ini AS bulan_ini,
               v_bulan_lalu AS bulan_lalu
        FROM public.vehicles
    ) t;

    RETURN v_result;
END;
$$;

CREATE OR REPLACE FUNCTION public.rpc_dashboard_grafik(p_tanggal_awal DATE)
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_result JSONB;
BEGIN
    PERFORM public.fn_require_admin();

    SELECT COALESCE(jsonb_agg(row_to_json(t)), '[]'::jsonb) INTO v_result
    FROM (
        SELECT EXTRACT(YEAR FROM payment_date)::INT AS tahun,
               EXTRACT(MONTH FROM payment_date)::INT AS bulan,
               COALESCE(SUM(amount), 0) AS total
        FROM public.payments
        WHERE payment_date >= p_tanggal_awal
        GROUP BY EXTRACT(YEAR FROM payment_date), EXTRACT(MONTH FROM payment_date)
    ) t;

    RETURN v_result;
END;
$$;

CREATE OR REPLACE FUNCTION public.rpc_dashboard_transaksi_aktif()
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_result JSONB;
BEGIN
    PERFORM public.fn_require_active_user();

    SELECT COALESCE(jsonb_agg(row_to_json(t)), '[]'::jsonb) INTO v_result
    FROM (
        SELECT r.rental_id,
               r.rental_code,
               c.full_name AS customer_name,
               (v.plate_number || ' - ' || v.brand || ' ' || v.model) AS vehicle_info,
               r.start_date,
               r.end_date,
               r.remaining_balance,
               r.status
        FROM public.rentals r
        INNER JOIN public.customers c ON r.customer_id = c.customer_id
        INNER JOIN public.vehicles v ON r.vehicle_id = v.vehicle_id
        WHERE r.status IN ('Active', 'Reserved')
        ORDER BY r.end_date ASC, r.rental_id DESC
    ) t;

    RETURN v_result;
END;
$$;

-- 5.3 Kendaraan (Vehicles)
CREATE OR REPLACE FUNCTION public.rpc_daftar_kendaraan(p_cari TEXT DEFAULT '', p_kategori TEXT DEFAULT '', p_status TEXT DEFAULT '')
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_cari TEXT := TRIM(COALESCE(p_cari, ''));
    v_kat TEXT := TRIM(COALESCE(p_kategori, ''));
    v_stat TEXT := TRIM(COALESCE(p_status, ''));
    v_result JSONB;
BEGIN
    PERFORM public.fn_require_active_user();

    SELECT COALESCE(jsonb_agg(row_to_json(t)), '[]'::jsonb) INTO v_result
    FROM (
        SELECT vehicle_id,
               plate_number,
               (brand || ' ' || model) AS unit_name,
               category,
               daily_rate,
               status
        FROM public.vehicles
        WHERE (v_cari = '' OR plate_number ILIKE '%' || v_cari || '%' OR brand ILIKE '%' || v_cari || '%' OR model ILIKE '%' || v_cari || '%')
          AND (v_kat = '' OR category = v_kat)
          AND (v_stat = '' OR status = v_stat)
        ORDER BY CASE status
            WHEN 'Available' THEN 1
            WHEN 'Reserved' THEN 2
            WHEN 'Rented' THEN 3
            WHEN 'Maintenance' THEN 4
            ELSE 5 END ASC,
            category ASC, brand ASC, model ASC, plate_number ASC
    ) t;

    RETURN v_result;
END;
$$;

CREATE OR REPLACE FUNCTION public.rpc_detail_kendaraan(p_vehicle_id INT)
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_result JSONB;
BEGIN
    PERFORM public.fn_require_active_user();

    SELECT COALESCE(jsonb_agg(row_to_json(t)), '[]'::jsonb) INTO v_result
    FROM (
        SELECT plate_number, brand, model, category, manufacture_year, transmission,
               daily_rate, late_fee_per_day, status,
               COALESCE(notes, '') AS notes,
               COALESCE(image_base64, '') AS image_base64
        FROM public.vehicles
        WHERE vehicle_id = p_vehicle_id
        LIMIT 1
    ) t;

    RETURN v_result;
END;
$$;

CREATE OR REPLACE FUNCTION public.rpc_riwayat_kendaraan(p_vehicle_id INT)
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_result JSONB;
BEGIN
    PERFORM public.fn_require_active_user();

    SELECT COALESCE(jsonb_agg(row_to_json(t)), '[]'::jsonb) INTO v_result
    FROM (
        SELECT r.rental_code,
               c.full_name AS info_relasi,
               (TO_CHAR(r.start_date, 'DD/MM/YY') || ' - ' || TO_CHAR(r.end_date, 'DD/MM/YY')) AS periode,
               r.end_date,
               r.total_rent_cost,
               r.remaining_balance,
               r.status
        FROM public.rentals r
        INNER JOIN public.customers c ON r.customer_id = c.customer_id
        WHERE r.vehicle_id = p_vehicle_id
        ORDER BY r.start_date DESC, r.rental_id DESC
    ) t;

    RETURN v_result;
END;
$$;

CREATE OR REPLACE FUNCTION public.rpc_simpan_kendaraan(
    p_vehicle_id INT,
    p_plat TEXT,
    p_merek TEXT,
    p_model TEXT,
    p_kategori TEXT,
    p_tahun INT,
    p_transmisi TEXT,
    p_tarif NUMERIC,
    p_denda NUMERIC,
    p_status TEXT,
    p_catatan TEXT,
    p_foto TEXT
)
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_plat TEXT := UPPER(TRIM(COALESCE(p_plat, '')));
    v_foto TEXT := NULLIF(TRIM(COALESCE(p_foto, '')), '');
BEGIN
    PERFORM public.fn_require_admin();

    IF EXISTS (
        SELECT 1 FROM public.vehicles
        WHERE UPPER(plate_number) = v_plat AND vehicle_id <> COALESCE(p_vehicle_id, 0)
    ) THEN
        RAISE EXCEPTION 'DUPLICATE_PLATE:Plat nomor kendaraan sudah terdaftar di database.';
    END IF;

    IF COALESCE(p_vehicle_id, 0) <= 0 THEN
        INSERT INTO public.vehicles (
            plate_number, brand, model, category, manufacture_year, transmission,
            daily_rate, late_fee_per_day, status, notes, image_base64
        )
        VALUES (
            v_plat, TRIM(p_merek), TRIM(p_model), TRIM(p_kategori), p_tahun, TRIM(p_transmisi),
            p_tarif, p_denda, TRIM(p_status), TRIM(COALESCE(p_catatan, '')), v_foto
        );
    ELSE
        IF EXISTS (
            SELECT 1 FROM public.operational_expenses
            WHERE vehicle_id = p_vehicle_id
              AND LOWER(COALESCE(expense_category, '')) = 'servis kendaraan'
              AND LOWER(COALESCE(maintenance_status, '')) = 'dalam proses'
        ) AND LOWER(TRIM(COALESCE(p_status, ''))) <> 'maintenance' THEN
            RAISE EXCEPTION 'Status kendaraan tidak dapat diubah manual karena masih ada servis Dalam Proses di menu Operasional.';
        END IF;

        IF EXISTS (
            SELECT 1 FROM public.rentals WHERE vehicle_id = p_vehicle_id AND status = 'Active'
        ) AND LOWER(TRIM(COALESCE(p_status, ''))) <> 'rented' THEN
            RAISE EXCEPTION 'Status kendaraan tidak dapat diubah manual karena sedang digunakan pada transaksi Active.';
        END IF;

        IF EXISTS (
            SELECT 1 FROM public.rentals WHERE vehicle_id = p_vehicle_id AND status = 'Reserved'
        ) AND LOWER(TRIM(COALESCE(p_status, ''))) = 'available' THEN
            RAISE EXCEPTION 'Kendaraan masih memiliki booking Reserved. Batalkan booking terlebih dahulu jika ingin mengubah status menjadi Available.';
        END IF;

        UPDATE public.vehicles
        SET plate_number = v_plat,
            brand = TRIM(p_merek),
            model = TRIM(p_model),
            category = TRIM(p_kategori),
            manufacture_year = p_tahun,
            transmission = TRIM(p_transmisi),
            daily_rate = p_tarif,
            late_fee_per_day = p_denda,
            status = TRIM(p_status),
            notes = TRIM(COALESCE(p_catatan, '')),
            image_base64 = v_foto
        WHERE vehicle_id = p_vehicle_id;
    END IF;

    RETURN jsonb_build_object('success', TRUE);
END;
$$;

CREATE OR REPLACE FUNCTION public.rpc_hapus_kendaraan(p_vehicle_id INT)
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_jml_sewa INT := 0;
    v_jml_biaya INT := 0;
BEGIN
    PERFORM public.fn_require_admin();

    SELECT COUNT(*)::INT INTO v_jml_sewa FROM public.rentals WHERE vehicle_id = p_vehicle_id;
    SELECT COUNT(*)::INT INTO v_jml_biaya FROM public.operational_expenses WHERE vehicle_id = p_vehicle_id;

    IF v_jml_sewa > 0 OR v_jml_biaya > 0 THEN
        RETURN jsonb_build_object(
            'deleted', FALSE,
            'rental_count', v_jml_sewa,
            'expense_count', v_jml_biaya
        );
    END IF;

    DELETE FROM public.vehicles WHERE vehicle_id = p_vehicle_id;
    RETURN jsonb_build_object('deleted', TRUE, 'rental_count', 0, 'expense_count', 0);
END;
$$;

-- 5.4 Pelanggan (Customers & CRM)
DROP FUNCTION IF EXISTS public.rpc_daftar_pelanggan(TEXT);
CREATE OR REPLACE FUNCTION public.rpc_daftar_pelanggan(
    p_cari TEXT DEFAULT '',
    p_filter TEXT DEFAULT ''
)
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_cari TEXT := TRIM(COALESCE(p_cari, ''));
    v_filter TEXT := LOWER(TRIM(COALESCE(p_filter, '')));
    v_result JSONB;
BEGIN
    PERFORM public.fn_require_active_user();

    SELECT COALESCE(jsonb_agg(row_to_json(t)), '[]'::jsonb) INTO v_result
    FROM (
        SELECT c.customer_id,
               c.full_name,
               c.phone_number,
               COALESCE(c.email, '') AS email,
               COALESCE(c.address, '') AS address,
               COUNT(r.rental_id)::INT AS total_rentals,
               MAX(r.start_date) AS last_rental_date
        FROM public.customers c
        LEFT JOIN public.rentals r ON c.customer_id = r.customer_id
        WHERE v_cari = ''
           OR c.full_name ILIKE '%' || v_cari || '%'
           OR c.phone_number ILIKE '%' || v_cari || '%'
           OR COALESCE(c.email, '') ILIKE '%' || v_cari || '%'
           OR COALESCE(c.address, '') ILIKE '%' || v_cari || '%'
        GROUP BY c.customer_id, c.full_name, c.phone_number, c.email, c.address
        HAVING (
            v_filter = ''
            OR v_filter IN ('semua', 'semua pelanggan')
            OR (v_filter = 'pernah menyewa' AND COUNT(r.rental_id) > 0)
            OR (v_filter = 'belum pernah sewa' AND COUNT(r.rental_id) = 0)
        )
        ORDER BY LOWER(c.full_name) ASC, c.full_name ASC, c.customer_id ASC
    ) t;

    RETURN v_result;
END;
$$;

CREATE OR REPLACE FUNCTION public.rpc_detail_pelanggan(p_customer_id INT)
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_result JSONB;
BEGIN
    PERFORM public.fn_require_active_user();

    SELECT COALESCE(jsonb_agg(row_to_json(t)), '[]'::jsonb) INTO v_result
    FROM (
        SELECT c.full_name,
               c.phone_number,
               COALESCE(c.email, '') AS email,
               COALESCE(c.address, '') AS address,
               COUNT(r.rental_id)::INT AS total_rentals,
               MAX(r.start_date) AS last_rental_date
        FROM public.customers c
        LEFT JOIN public.rentals r ON c.customer_id = r.customer_id
        WHERE c.customer_id = p_customer_id
        GROUP BY c.customer_id, c.full_name, c.phone_number, c.email, c.address
        LIMIT 1
    ) t;

    RETURN v_result;
END;
$$;

CREATE OR REPLACE FUNCTION public.rpc_riwayat_pelanggan(p_customer_id INT)
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_result JSONB;
BEGIN
    PERFORM public.fn_require_active_user();

    SELECT COALESCE(jsonb_agg(row_to_json(t)), '[]'::jsonb) INTO v_result
    FROM (
        SELECT r.rental_code,
               (v.plate_number || ' - ' || v.brand || ' ' || v.model) AS info_relasi,
               (TO_CHAR(r.start_date, 'DD/MM/YY') || ' - ' || TO_CHAR(r.end_date, 'DD/MM/YY')) AS periode,
               r.end_date,
               r.total_rent_cost,
               r.remaining_balance,
               r.status
        FROM public.rentals r
        INNER JOIN public.vehicles v ON r.vehicle_id = v.vehicle_id
        WHERE r.customer_id = p_customer_id
        ORDER BY r.start_date DESC, r.rental_id DESC
    ) t;

    RETURN v_result;
END;
$$;

DROP FUNCTION IF EXISTS public.rpc_simpan_pelanggan(INT, TEXT, TEXT, TEXT, TEXT, TEXT, TEXT);
CREATE OR REPLACE FUNCTION public.rpc_simpan_pelanggan(
    p_customer_id INT,
    p_nama TEXT,
    p_telepon TEXT,
    p_email TEXT,
    p_alamat TEXT
)
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_telepon TEXT := TRIM(COALESCE(p_telepon, ''));
    v_digit TEXT := REGEXP_REPLACE(TRIM(COALESCE(p_telepon, '')), '\D', '', 'g');
    v_id_out INT;
BEGIN
    PERFORM public.fn_require_active_user();

    IF EXISTS (
        SELECT 1 FROM public.customers
        WHERE customer_id <> COALESCE(p_customer_id, 0)
          AND (
              LOWER(TRIM(COALESCE(phone_number, ''))) = LOWER(v_telepon)
              OR (v_digit <> '' AND REGEXP_REPLACE(COALESCE(phone_number, ''), '\D', '', 'g') = v_digit)
          )
    ) THEN
        RAISE EXCEPTION 'DUPLICATE_PHONE:Nomor telepon tersebut sudah terdaftar pada pelanggan lain.';
    END IF;

    IF COALESCE(p_customer_id, 0) <= 0 THEN
        INSERT INTO public.customers (identity_number, full_name, phone_number, email, address, id_card_base64)
        VALUES (NULL, TRIM(p_nama), v_telepon, TRIM(COALESCE(p_email, '')), TRIM(COALESCE(p_alamat, '')), NULL)
        RETURNING customer_id INTO v_id_out;
    ELSE
        UPDATE public.customers
        SET identity_number = NULL,
            full_name = TRIM(p_nama),
            phone_number = v_telepon,
            email = TRIM(COALESCE(p_email, '')),
            address = TRIM(COALESCE(p_alamat, '')),
            id_card_base64 = NULL
        WHERE customer_id = p_customer_id
        RETURNING customer_id INTO v_id_out;
    END IF;

    RETURN jsonb_build_object('success', TRUE, 'customer_id', v_id_out);
END;
$$;

CREATE OR REPLACE FUNCTION public.rpc_hapus_pelanggan(p_customer_id INT)
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_jml_sewa INT := 0;
BEGIN
    PERFORM public.fn_require_admin();

    SELECT COUNT(*)::INT INTO v_jml_sewa FROM public.rentals WHERE customer_id = p_customer_id;
    IF v_jml_sewa > 0 THEN
        RETURN jsonb_build_object('deleted', FALSE, 'rental_count', v_jml_sewa);
    END IF;

    DELETE FROM public.customers WHERE customer_id = p_customer_id;
    RETURN jsonb_build_object('deleted', TRUE, 'rental_count', 0);
END;
$$;

-- 5.5 Sopir (Drivers)
CREATE OR REPLACE FUNCTION public.rpc_daftar_sopir(p_cari TEXT DEFAULT '', p_status TEXT DEFAULT '')
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_cari TEXT := TRIM(COALESCE(p_cari, ''));
    v_stat TEXT := TRIM(COALESCE(p_status, ''));
    v_result JSONB;
BEGIN
    PERFORM public.fn_require_active_user();

    SELECT COALESCE(jsonb_agg(row_to_json(t)), '[]'::jsonb) INTO v_result
    FROM (
        SELECT driver_id, full_name, phone_number, license_number, daily_rate, status, COALESCE(notes, '') AS notes
        FROM public.drivers
        WHERE (v_cari = '' OR full_name ILIKE '%' || v_cari || '%' OR phone_number ILIKE '%' || v_cari || '%' OR license_number ILIKE '%' || v_cari || '%')
          AND (v_stat = '' OR status = v_stat)
        ORDER BY CASE status WHEN 'Available' THEN 1 WHEN 'On Duty' THEN 2 ELSE 3 END ASC, full_name ASC
    ) t;

    RETURN v_result;
END;
$$;

CREATE OR REPLACE FUNCTION public.rpc_detail_sopir(p_driver_id INT)
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_result JSONB;
BEGIN
    PERFORM public.fn_require_active_user();

    SELECT COALESCE(jsonb_agg(row_to_json(t)), '[]'::jsonb) INTO v_result
    FROM (
        SELECT full_name, phone_number, license_number, daily_rate, status, COALESCE(notes, '') AS notes
        FROM public.drivers
        WHERE driver_id = p_driver_id
        LIMIT 1
    ) t;

    RETURN v_result;
END;
$$;

CREATE OR REPLACE FUNCTION public.rpc_simpan_sopir(
    p_driver_id INT,
    p_nama TEXT,
    p_telp TEXT,
    p_sim TEXT,
    p_tarif NUMERIC,
    p_status TEXT,
    p_notes TEXT
)
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
BEGIN
    PERFORM public.fn_require_admin();

    IF COALESCE(p_driver_id, 0) <= 0 THEN
        INSERT INTO public.drivers (full_name, phone_number, license_number, daily_rate, status, notes)
        VALUES (TRIM(p_nama), TRIM(p_telp), TRIM(p_sim), p_tarif, TRIM(p_status), TRIM(COALESCE(p_notes, '')));
    ELSE
        IF EXISTS (
            SELECT 1 FROM public.rentals WHERE driver_id = p_driver_id AND status = 'Active'
        ) AND LOWER(TRIM(COALESCE(p_status, ''))) <> 'on duty' THEN
            RAISE EXCEPTION 'Status sopir tidak dapat diubah manual karena sedang bertugas pada transaksi sewa Active.';
        END IF;

        UPDATE public.drivers
        SET full_name = TRIM(p_nama),
            phone_number = TRIM(p_telp),
            license_number = TRIM(p_sim),
            daily_rate = p_tarif,
            status = TRIM(p_status),
            notes = TRIM(COALESCE(p_notes, ''))
        WHERE driver_id = p_driver_id;
    END IF;

    RETURN jsonb_build_object('success', TRUE);
END;
$$;

CREATE OR REPLACE FUNCTION public.rpc_toggle_status_sopir(p_driver_id INT, p_status_baru TEXT)
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
BEGIN
    PERFORM public.fn_require_admin();

    UPDATE public.drivers
    SET status = TRIM(p_status_baru)
    WHERE driver_id = p_driver_id;

    RETURN jsonb_build_object('success', TRUE);
END;
$$;

CREATE OR REPLACE FUNCTION public.rpc_riwayat_sopir(p_driver_id INT)
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_result JSONB;
BEGIN
    PERFORM public.fn_require_active_user();

    SELECT COALESCE(jsonb_agg(row_to_json(t)), '[]'::jsonb) INTO v_result
    FROM (
        SELECT r.rental_code,
               (v.plate_number || ' - ' || v.brand || ' ' || v.model) AS info_relasi,
               (TO_CHAR(r.start_date, 'DD/MM/YY') || ' - ' || TO_CHAR(r.end_date, 'DD/MM/YY')) AS periode,
               r.end_date,
               r.total_rent_cost,
               r.remaining_balance,
               r.status
        FROM public.rentals r
        INNER JOIN public.vehicles v ON r.vehicle_id = v.vehicle_id
        WHERE r.driver_id = p_driver_id
        ORDER BY r.start_date DESC, r.rental_id DESC
    ) t;

    RETURN v_result;
END;
$$;

-- 5.6 Kode Promo (Promos)
CREATE OR REPLACE FUNCTION public.rpc_daftar_promo(p_cari TEXT DEFAULT '', p_filter_aktif INT DEFAULT 0)
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_cari TEXT := TRIM(COALESCE(p_cari, ''));
    v_result JSONB;
BEGIN
    PERFORM public.fn_require_admin();

    SELECT COALESCE(jsonb_agg(row_to_json(t)), '[]'::jsonb) INTO v_result
    FROM (
        SELECT promo_id,
               promo_code,
               title,
               discount_type,
               discount_value,
               min_duration_days,
               (TO_CHAR(valid_from, 'DD/MM/YY') || ' - ' || TO_CHAR(valid_until, 'DD/MM/YY')) AS valid_period,
               CASE WHEN is_active THEN 'Aktif' ELSE 'Nonaktif' END AS status_text,
               is_active
        FROM public.promos
        WHERE (v_cari = '' OR promo_code ILIKE '%' || v_cari || '%' OR title ILIKE '%' || v_cari || '%')
          AND (p_filter_aktif = 0 OR (p_filter_aktif = 1 AND is_active = TRUE) OR (p_filter_aktif = 2 AND is_active = FALSE))
        ORDER BY is_active DESC, promo_id DESC
    ) t;

    RETURN v_result;
END;
$$;

CREATE OR REPLACE FUNCTION public.rpc_detail_promo(p_promo_id INT)
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_result JSONB;
BEGIN
    PERFORM public.fn_require_admin();

    SELECT COALESCE(jsonb_agg(row_to_json(t)), '[]'::jsonb) INTO v_result
    FROM (
        SELECT promo_code, title, discount_type, discount_value, min_duration_days,
               valid_from, valid_until, is_active, COALESCE(notes, '') AS notes
        FROM public.promos
        WHERE promo_id = p_promo_id
        LIMIT 1
    ) t;

    RETURN v_result;
END;
$$;

CREATE OR REPLACE FUNCTION public.rpc_simpan_promo(
    p_promo_id INT,
    p_kode TEXT,
    p_judul TEXT,
    p_tipe TEXT,
    p_nilai NUMERIC,
    p_min_durasi INT,
    p_dari DATE,
    p_sampai DATE,
    p_aktif BOOLEAN,
    p_notes TEXT
)
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_kode TEXT := UPPER(TRIM(COALESCE(p_kode, '')));
BEGIN
    PERFORM public.fn_require_admin();

    IF EXISTS (
        SELECT 1 FROM public.promos
        WHERE UPPER(promo_code) = v_kode AND promo_id <> COALESCE(p_promo_id, 0)
    ) THEN
        RAISE EXCEPTION 'DUPLICATE_PROMO:Kode promo sudah digunakan.';
    END IF;

    IF COALESCE(p_promo_id, 0) <= 0 THEN
        INSERT INTO public.promos (
            promo_code, title, discount_type, discount_value, min_duration_days,
            valid_from, valid_until, is_active, notes
        )
        VALUES (
            v_kode, TRIM(p_judul), TRIM(p_tipe), p_nilai, p_min_durasi,
            p_dari, p_sampai, COALESCE(p_aktif, TRUE), TRIM(COALESCE(p_notes, ''))
        );
    ELSE
        UPDATE public.promos
        SET promo_code = v_kode,
            title = TRIM(p_judul),
            discount_type = TRIM(p_tipe),
            discount_value = p_nilai,
            min_duration_days = p_min_durasi,
            valid_from = p_dari,
            valid_until = p_sampai,
            is_active = COALESCE(p_aktif, TRUE),
            notes = TRIM(COALESCE(p_notes, ''))
        WHERE promo_id = p_promo_id;
    END IF;

    RETURN jsonb_build_object('success', TRUE);
END;
$$;

CREATE OR REPLACE FUNCTION public.rpc_toggle_status_promo(p_promo_id INT, p_is_active BOOLEAN)
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
BEGIN
    PERFORM public.fn_require_admin();

    UPDATE public.promos
    SET is_active = COALESCE(p_is_active, FALSE)
    WHERE promo_id = p_promo_id;

    RETURN jsonb_build_object('success', TRUE);
END;
$$;

CREATE OR REPLACE FUNCTION public.rpc_cek_kode_promo(p_kode TEXT)
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_kode TEXT := UPPER(TRIM(COALESCE(p_kode, '')));
    v_result JSONB;
BEGIN
    PERFORM public.fn_require_active_user();

    SELECT COALESCE(jsonb_agg(row_to_json(t)), '[]'::jsonb) INTO v_result
    FROM (
        SELECT promo_code, title, discount_type, discount_value, min_duration_days,
               valid_from, valid_until, is_active
        FROM public.promos
        WHERE UPPER(promo_code) = v_kode
        LIMIT 1
    ) t;

    RETURN v_result;
END;
$$;

-- 5.7 Transaksi Sewa, Pembayaran, Perpanjangan, Pengembalian (+ Redaksi Privasi) & Jadwal
CREATE OR REPLACE FUNCTION public.rpc_daftar_transaksi(p_cari TEXT DEFAULT '', p_status TEXT DEFAULT '')
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_cari TEXT := TRIM(COALESCE(p_cari, ''));
    v_stat TEXT := TRIM(COALESCE(p_status, ''));
    v_result JSONB;
BEGIN
    PERFORM public.fn_require_active_user();

    SELECT COALESCE(jsonb_agg(row_to_json(t)), '[]'::jsonb) INTO v_result
    FROM (
        SELECT r.rental_id,
               r.rental_code,
               c.full_name AS customer_name,
               (v.plate_number || ' - ' || v.brand || ' ' || v.model) AS vehicle_info,
               CASE WHEN r.driver_id IS NOT NULL THEN COALESCE(d.full_name, 'Dengan Sopir') ELSE 'Lepas Kunci' END AS driver_info,
               r.start_date,
               r.end_date,
               (TO_CHAR(r.start_date, 'DD/MM/YY') || ' - ' || TO_CHAR(r.end_date, 'DD/MM/YY')) AS rental_period,
               r.total_rent_cost,
               r.remaining_balance,
               r.status
        FROM public.rentals r
        INNER JOIN public.customers c ON r.customer_id = c.customer_id
        INNER JOIN public.vehicles v ON r.vehicle_id = v.vehicle_id
        LEFT JOIN public.drivers d ON r.driver_id = d.driver_id
        WHERE (v_cari = '' OR r.rental_code ILIKE '%' || v_cari || '%' OR c.full_name ILIKE '%' || v_cari || '%' OR v.plate_number ILIKE '%' || v_cari || '%')
          AND (v_stat = '' OR r.status = v_stat)
        ORDER BY r.rental_id DESC
    ) t;

    RETURN v_result;
END;
$$;

CREATE OR REPLACE FUNCTION public.rpc_kode_sewa_baru(p_prefix TEXT)
RETURNS INT
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_max INT := 0;
BEGIN
    PERFORM public.fn_require_active_user();

    SELECT COALESCE(MAX(CAST(RIGHT(rental_code, 3) AS INT)), 0)
    INTO v_max
    FROM public.rentals
    WHERE rental_code LIKE p_prefix || '%';

    RETURN COALESCE(v_max, 0);
END;
$$;

CREATE OR REPLACE FUNCTION public.rpc_dropdown_pelanggan()
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_result JSONB;
BEGIN
    PERFORM public.fn_require_active_user();

    SELECT COALESCE(jsonb_agg(row_to_json(t)), '[]'::jsonb) INTO v_result
    FROM (
        SELECT customer_id,
               full_name,
               COALESCE(phone_number, '') AS phone_number,
               (full_name || ' - ' || COALESCE(phone_number, '-')) AS display_name
        FROM public.customers
        ORDER BY LOWER(full_name) ASC, full_name ASC, customer_id ASC
    ) t;

    RETURN v_result;
END;
$$;

CREATE OR REPLACE FUNCTION public.rpc_kendaraan_tersedia_tanggal(p_start_date DATE, p_end_date DATE)
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_result JSONB;
BEGIN
    PERFORM public.fn_require_active_user();

    SELECT COALESCE(jsonb_agg(row_to_json(t)), '[]'::jsonb) INTO v_result
    FROM (
        SELECT v.vehicle_id, v.plate_number, v.brand, v.model, v.daily_rate, v.status
        FROM public.vehicles v
        WHERE v.status <> 'Maintenance'
          AND NOT EXISTS (
              SELECT 1 FROM public.rentals r
              WHERE r.vehicle_id = v.vehicle_id
                AND r.status IN ('Reserved', 'Active')
                AND r.start_date <= p_end_date
                AND r.end_date >= p_start_date
          )
        ORDER BY CASE v.status WHEN 'Available' THEN 1 WHEN 'Reserved' THEN 2 WHEN 'Rented' THEN 3 ELSE 4 END ASC, v.plate_number ASC
    ) t;

    RETURN v_result;
END;
$$;

CREATE OR REPLACE FUNCTION public.rpc_sopir_tersedia_tanggal(p_start_date DATE, p_end_date DATE)
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_result JSONB;
BEGIN
    PERFORM public.fn_require_active_user();

    SELECT COALESCE(jsonb_agg(row_to_json(t)), '[]'::jsonb) INTO v_result
    FROM (
        SELECT d.driver_id, d.full_name, d.license_number, d.daily_rate, d.status
        FROM public.drivers d
        WHERE d.status <> 'Inactive'
          AND NOT EXISTS (
              SELECT 1 FROM public.rentals r
              WHERE r.driver_id = d.driver_id
                AND r.status IN ('Reserved', 'Active')
                AND r.start_date <= p_end_date
                AND r.end_date >= p_start_date
          )
        ORDER BY CASE d.status WHEN 'Available' THEN 1 ELSE 2 END ASC, d.full_name ASC
    ) t;

    RETURN v_result;
END;
$$;

CREATE OR REPLACE FUNCTION public.rpc_cek_bentrok_kendaraan(
    p_vehicle_id INT,
    p_start_date DATE,
    p_end_date DATE,
    p_exclude_rental_id INT DEFAULT 0
)
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_result JSONB;
BEGIN
    PERFORM public.fn_require_active_user();

    SELECT COALESCE(jsonb_agg(row_to_json(t)), '[]'::jsonb) INTO v_result
    FROM (
        SELECT rental_code, start_date, end_date
        FROM public.rentals
        WHERE vehicle_id = p_vehicle_id
          AND rental_id <> COALESCE(p_exclude_rental_id, 0)
          AND status IN ('Reserved', 'Active')
          AND start_date <= p_end_date
          AND end_date >= p_start_date
        LIMIT 1
    ) t;

    RETURN v_result;
END;
$$;

CREATE OR REPLACE FUNCTION public.rpc_cek_bentrok_sopir(
    p_driver_id INT,
    p_start_date DATE,
    p_end_date DATE,
    p_exclude_rental_id INT DEFAULT 0
)
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_result JSONB;
BEGIN
    PERFORM public.fn_require_active_user();

    SELECT COALESCE(jsonb_agg(row_to_json(t)), '[]'::jsonb) INTO v_result
    FROM (
        SELECT rental_code, start_date, end_date
        FROM public.rentals
        WHERE driver_id = p_driver_id
          AND rental_id <> COALESCE(p_exclude_rental_id, 0)
          AND status IN ('Reserved', 'Active')
          AND start_date <= p_end_date
          AND end_date >= p_start_date
        LIMIT 1
    ) t;

    RETURN v_result;
END;
$$;

DROP FUNCTION IF EXISTS public.rpc_simpan_sewa_baru(INT, INT, INT, NUMERIC, TEXT, NUMERIC, DATE, DATE, INT, NUMERIC, NUMERIC, NUMERIC, NUMERIC, TEXT, TEXT);
CREATE OR REPLACE FUNCTION public.rpc_simpan_sewa_baru(
    p_customer_id INT,
    p_vehicle_id INT,
    p_driver_id INT,
    p_driver_fee NUMERIC,
    p_promo_code TEXT,
    p_discount_amount NUMERIC,
    p_start_date DATE,
    p_end_date DATE,
    p_durasi INT,
    p_tarif NUMERIC,
    p_total NUMERIC,
    p_dp NUMERIC,
    p_sisa NUMERIC,
    p_metode_bayar TEXT,
    p_notes TEXT,
    p_collateral_type TEXT DEFAULT 'KTP Asli (Dititipkan di Toko)'
)
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_user_id INT;
    v_prefix TEXT := 'RNT-' || TO_CHAR(CURRENT_DATE, 'YYYYMM') || '-';
    v_urutan INT;
    v_kode_sewa TEXT;
    v_status_sewa TEXT;
    v_status_unit_saat_ini TEXT;
    v_rental_id INT;
    v_promo TEXT := NULLIF(UPPER(TRIM(COALESCE(p_promo_code, ''))), '');
    v_collateral TEXT := COALESCE(NULLIF(TRIM(COALESCE(p_collateral_type, '')), ''), 'KTP Asli (Dititipkan di Toko)');
BEGIN
    v_user_id := public.fn_require_active_user();

    SELECT status INTO v_status_unit_saat_ini
    FROM public.vehicles
    WHERE vehicle_id = p_vehicle_id
    LIMIT 1;

    IF LOWER(COALESCE(v_status_unit_saat_ini, '')) = 'maintenance' THEN
        RAISE EXCEPTION 'Unit kendaraan sedang berstatus Maintenance dan belum dapat disewakan.';
    END IF;

    IF EXISTS (
        SELECT 1 FROM public.rentals
        WHERE vehicle_id = p_vehicle_id
          AND status IN ('Reserved', 'Active')
          AND start_date <= p_end_date AND end_date >= p_start_date
    ) THEN
        RAISE EXCEPTION 'Unit kendaraan sudah terjadwal pada rentang tanggal tersebut.';
    END IF;

    IF COALESCE(p_driver_id, 0) > 0 AND EXISTS (
        SELECT 1 FROM public.rentals
        WHERE driver_id = p_driver_id
          AND status IN ('Reserved', 'Active')
          AND start_date <= p_end_date AND end_date >= p_start_date
    ) THEN
        RAISE EXCEPTION 'Sopir yang dipilih sudah terjadwal pada rentang tanggal tersebut.';
    END IF;

    SELECT COALESCE(MAX(CAST(RIGHT(rental_code, 3) AS INT)), 0) + 1
    INTO v_urutan
    FROM public.rentals
    WHERE rental_code LIKE v_prefix || '%';

    v_kode_sewa := v_prefix || LPAD(v_urutan::TEXT, 3, '0');
    v_status_sewa := CASE WHEN p_start_date > CURRENT_DATE THEN 'Reserved' ELSE 'Active' END;

    INSERT INTO public.rentals (
        rental_code, customer_id, vehicle_id, driver_id, driver_fee_per_day,
        promo_code, discount_amount, user_id, start_date, end_date,
        duration_days, daily_rate_snapshot, total_rent_cost, dp_paid,
        remaining_balance, status, notes, collateral_type
    )
    VALUES (
        v_kode_sewa,
        p_customer_id,
        p_vehicle_id,
        CASE WHEN COALESCE(p_driver_id, 0) > 0 THEN p_driver_id ELSE NULL END,
        CASE WHEN COALESCE(p_driver_id, 0) > 0 THEN COALESCE(p_driver_fee, 0) ELSE 0 END,
        CASE WHEN v_promo IS NOT NULL AND COALESCE(p_discount_amount, 0) > 0 THEN v_promo ELSE NULL END,
        CASE WHEN v_promo IS NOT NULL AND COALESCE(p_discount_amount, 0) > 0 THEN p_discount_amount ELSE 0 END,
        v_user_id,
        p_start_date,
        p_end_date,
        p_durasi,
        p_tarif,
        p_total,
        p_dp,
        p_sisa,
        v_status_sewa,
        TRIM(COALESCE(p_notes, '')),
        v_collateral
    )
    RETURNING rental_id INTO v_rental_id;

    IF COALESCE(p_dp, 0) > 0 THEN
        INSERT INTO public.payments (
            rental_id, user_id, payment_type, amount, payment_method, payment_date, notes
        )
        VALUES (
            v_rental_id, v_user_id, 'DP', p_dp, TRIM(COALESCE(p_metode_bayar, 'Cash')),
            CURRENT_TIMESTAMP, 'Pembayaran awal transaksi ' || v_kode_sewa
        );
    END IF;

    PERFORM public.fn_sinkronkan_status_kendaraan(p_vehicle_id);

    IF COALESCE(p_driver_id, 0) > 0 THEN
        PERFORM public.fn_sinkronkan_status_sopir(p_driver_id);
    END IF;

    RETURN jsonb_build_object('success', TRUE, 'rental_id', v_rental_id, 'rental_code', v_kode_sewa);
END;
$$;

CREATE OR REPLACE FUNCTION public.rpc_detail_perpanjang_sewa(p_rental_id INT)
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_result JSONB;
BEGIN
    PERFORM public.fn_require_active_user();

    SELECT COALESCE(jsonb_agg(row_to_json(t)), '[]'::jsonb) INTO v_result
    FROM (
        SELECT r.rental_id, r.rental_code, r.vehicle_id, COALESCE(r.driver_id, 0) AS driver_id,
               r.start_date, r.end_date, r.duration_days, r.daily_rate_snapshot,
               COALESCE(r.driver_fee_per_day, 0) AS driver_fee_per_day,
               r.total_rent_cost, r.remaining_balance, r.status, COALESCE(r.notes, '') AS notes,
               c.full_name, v.plate_number, v.brand, v.model, COALESCE(d.full_name, '') AS driver_name
        FROM public.rentals r
        INNER JOIN public.customers c ON r.customer_id = c.customer_id
        INNER JOIN public.vehicles v ON r.vehicle_id = v.vehicle_id
        LEFT JOIN public.drivers d ON r.driver_id = d.driver_id
        WHERE r.rental_id = p_rental_id
        LIMIT 1
    ) t;

    RETURN v_result;
END;
$$;

CREATE OR REPLACE FUNCTION public.rpc_simpan_perpanjang_sewa(
    p_rental_id INT,
    p_end_date DATE,
    p_durasi INT,
    p_total_cost NUMERIC,
    p_bayar_tambahan NUMERIC,
    p_sisa NUMERIC,
    p_notes TEXT,
    p_metode_bayar TEXT,
    p_ket_bayar TEXT
)
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_user_id INT;
    v_updated INT := 0;
BEGIN
    v_user_id := public.fn_require_active_user();

    UPDATE public.rentals
    SET end_date = p_end_date,
        duration_days = p_durasi,
        total_rent_cost = p_total_cost,
        dp_paid = dp_paid + COALESCE(p_bayar_tambahan, 0),
        remaining_balance = p_sisa,
        notes = COALESCE(p_notes, '')
    WHERE rental_id = p_rental_id
      AND status = 'Active';

    GET DIAGNOSTICS v_updated = ROW_COUNT;
    IF v_updated <= 0 THEN
        RETURN jsonb_build_object('success', FALSE, 'message', 'Transaksi ini tidak lagi berstatus Active sehingga tidak dapat diperpanjang.');
    END IF;

    IF COALESCE(p_bayar_tambahan, 0) > 0 THEN
        INSERT INTO public.payments (
            rental_id, user_id, payment_type, amount, payment_method, payment_date, notes
        )
        VALUES (
            p_rental_id, v_user_id, 'Pelunasan', p_bayar_tambahan,
            TRIM(COALESCE(p_metode_bayar, 'Cash')), CURRENT_TIMESTAMP, COALESCE(p_ket_bayar, '')
        );
    END IF;

    RETURN jsonb_build_object('success', TRUE);
END;
$$;

CREATE OR REPLACE FUNCTION public.rpc_detail_pengembalian_sewa(p_rental_id INT)
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_result JSONB;
BEGIN
    PERFORM public.fn_require_active_user();

    SELECT COALESCE(jsonb_agg(row_to_json(t)), '[]'::jsonb) INTO v_result
    FROM (
        SELECT r.rental_id, r.rental_code, r.vehicle_id, COALESCE(r.driver_id, 0) AS driver_id,
               r.end_date, r.remaining_balance,
               c.full_name, COALESCE(c.phone_number, '-') AS phone_number,
               COALESCE(r.collateral_type, 'KTP Asli (Dititipkan di Toko)') AS collateral_type,
               v.plate_number, v.brand, v.model, v.late_fee_per_day
        FROM public.rentals r
        INNER JOIN public.customers c ON r.customer_id = c.customer_id
        INNER JOIN public.vehicles v ON r.vehicle_id = v.vehicle_id
        WHERE r.rental_id = p_rental_id
        LIMIT 1
    ) t;

    RETURN v_result;
END;
$$;

CREATE OR REPLACE FUNCTION public.rpc_proses_pengembalian(
    p_rental_id INT,
    p_actual_date DATE,
    p_late_days INT,
    p_late_fee NUMERIC,
    p_damage_fee NUMERIC,
    p_condition TEXT,
    p_final_amount NUMERIC,
    p_notes TEXT,
    p_metode_bayar TEXT,
    p_kode_sewa TEXT
)
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_user_id INT;
    v_vehicle_id INT := 0;
    v_driver_id INT := 0;
    v_tipe_bayar TEXT;
BEGIN
    v_user_id := public.fn_require_active_user();

    SELECT vehicle_id, COALESCE(driver_id, 0)
    INTO v_vehicle_id, v_driver_id
    FROM public.rentals
    WHERE rental_id = p_rental_id
    LIMIT 1;

    IF COALESCE(v_vehicle_id, 0) <= 0 THEN
        RAISE EXCEPTION 'Data transaksi sewa tidak ditemukan.';
    END IF;

    INSERT INTO public.returns (
        rental_id, user_id, actual_return_date, late_days, late_fee,
        damage_fee, vehicle_condition, final_settled_amount, notes
    )
    VALUES (
        p_rental_id, v_user_id, p_actual_date, p_late_days, p_late_fee,
        p_damage_fee, TRIM(COALESCE(p_condition, 'Baik / Normal')),
        p_final_amount, TRIM(COALESCE(p_notes, ''))
    );

    IF COALESCE(p_final_amount, 0) > 0 THEN
        v_tipe_bayar := CASE WHEN (COALESCE(p_late_fee, 0) + COALESCE(p_damage_fee, 0)) > 0 THEN 'Denda & Tambahan' ELSE 'Pelunasan' END;
        INSERT INTO public.payments (
            rental_id, user_id, payment_type, amount, payment_method, payment_date, notes
        )
        VALUES (
            p_rental_id, v_user_id, v_tipe_bayar, p_final_amount,
            TRIM(COALESCE(p_metode_bayar, 'Cash')), CURRENT_TIMESTAMP,
            'Pelunasan pengembalian ' || COALESCE(p_kode_sewa, '')
        );
    END IF;

    UPDATE public.rentals
    SET status = 'Completed',
        remaining_balance = 0
    WHERE rental_id = p_rental_id;

    PERFORM public.fn_sinkronkan_status_kendaraan(v_vehicle_id);

    IF v_driver_id > 0 THEN
        PERFORM public.fn_sinkronkan_status_sopir(v_driver_id);
    END IF;

    RETURN jsonb_build_object('success', TRUE);
END;
$$;

CREATE OR REPLACE FUNCTION public.rpc_detail_pembayaran_sewa(p_rental_id INT)
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_result JSONB;
BEGIN
    PERFORM public.fn_require_active_user();

    SELECT COALESCE(jsonb_agg(row_to_json(t)), '[]'::jsonb) INTO v_result
    FROM (
        SELECT r.rental_code, r.total_rent_cost, r.dp_paid,
               GREATEST(COALESCE((SELECT SUM(p.amount) FROM public.payments p WHERE p.rental_id = r.rental_id), 0), r.dp_paid) AS total_paid_actual,
               r.remaining_balance, r.status,
               c.full_name, v.plate_number, v.brand, v.model
        FROM public.rentals r
        INNER JOIN public.customers c ON r.customer_id = c.customer_id
        INNER JOIN public.vehicles v ON r.vehicle_id = v.vehicle_id
        WHERE r.rental_id = p_rental_id
        LIMIT 1
    ) t;

    RETURN v_result;
END;
$$;

CREATE OR REPLACE FUNCTION public.rpc_riwayat_pembayaran_sewa(p_rental_id INT)
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_result JSONB;
BEGIN
    PERFORM public.fn_require_active_user();

    SELECT COALESCE(jsonb_agg(row_to_json(t)), '[]'::jsonb) INTO v_result
    FROM (
        SELECT p.payment_date, p.payment_type, p.payment_method, p.amount,
               COALESCE(u.full_name, '-') AS officer_name, COALESCE(p.notes, '') AS notes
        FROM public.payments p
        LEFT JOIN public.users u ON p.user_id = u.user_id
        WHERE p.rental_id = p_rental_id
        ORDER BY p.payment_date DESC, p.payment_id DESC
    ) t;

    RETURN v_result;
END;
$$;

CREATE OR REPLACE FUNCTION public.rpc_simpan_pembayaran_sewa(
    p_rental_id INT,
    p_amount NUMERIC,
    p_method TEXT,
    p_notes TEXT
)
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_user_id INT;
BEGIN
    v_user_id := public.fn_require_active_user();

    INSERT INTO public.payments (
        rental_id, user_id, payment_type, amount, payment_method, payment_date, notes
    )
    VALUES (
        p_rental_id, v_user_id, 'Pelunasan', p_amount,
        TRIM(COALESCE(p_method, 'Cash')), CURRENT_TIMESTAMP, TRIM(COALESCE(p_notes, ''))
    );

    UPDATE public.rentals
    SET dp_paid = dp_paid + p_amount,
        remaining_balance = GREATEST(0, remaining_balance - p_amount)
    WHERE rental_id = p_rental_id;

    RETURN jsonb_build_object('success', TRUE);
END;
$$;

CREATE OR REPLACE FUNCTION public.rpc_batalkan_sewa(p_rental_id INT)
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_vehicle_id INT := 0;
    v_driver_id INT := 0;
    v_status_sewa TEXT := '';
BEGIN
    PERFORM public.fn_require_active_user();

    SELECT vehicle_id, COALESCE(driver_id, 0), COALESCE(status, '')
    INTO v_vehicle_id, v_driver_id, v_status_sewa
    FROM public.rentals
    WHERE rental_id = p_rental_id
    LIMIT 1;

    IF COALESCE(v_vehicle_id, 0) <= 0 THEN
        RAISE EXCEPTION 'Data transaksi sewa tidak ditemukan.';
    END IF;

    IF v_status_sewa NOT IN ('Active', 'Reserved') THEN
        RAISE EXCEPTION 'Hanya transaksi berstatus Active atau Reserved yang dapat dibatalkan.';
    END IF;

    IF v_status_sewa = 'Active' AND NOT public.fn_is_admin() THEN
        RAISE EXCEPTION 'Hanya Admin yang dapat membatalkan transaksi yang sudah berjalan (Active).';
    END IF;

    UPDATE public.rentals SET status = 'Cancelled' WHERE rental_id = p_rental_id;

    IF v_vehicle_id > 0 THEN
        PERFORM public.fn_sinkronkan_status_kendaraan(v_vehicle_id);
    END IF;

    IF v_driver_id > 0 THEN
        PERFORM public.fn_sinkronkan_status_sopir(v_driver_id);
    END IF;

    RETURN jsonb_build_object('success', TRUE);
END;
$$;

CREATE OR REPLACE FUNCTION public.rpc_aktifkan_sewa(p_rental_id INT)
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_vehicle_id INT := 0;
    v_driver_id INT := 0;
BEGIN
    PERFORM public.fn_require_active_user();

    SELECT vehicle_id, COALESCE(driver_id, 0)
    INTO v_vehicle_id, v_driver_id
    FROM public.rentals
    WHERE rental_id = p_rental_id AND status = 'Reserved'
    LIMIT 1;

    IF COALESCE(v_vehicle_id, 0) <= 0 THEN
        RETURN jsonb_build_object('success', FALSE, 'message', 'Transaksi ini tidak lagi berstatus Reserved.');
    END IF;

    IF EXISTS (
        SELECT 1 FROM public.vehicles WHERE vehicle_id = v_vehicle_id AND LOWER(COALESCE(status, '')) = 'maintenance'
    ) THEN
        RETURN jsonb_build_object('success', FALSE, 'message', 'Kendaraan sedang dalam status Maintenance sehingga belum dapat diserahkan.');
    END IF;

    IF EXISTS (
        SELECT 1 FROM public.rentals
        WHERE vehicle_id = v_vehicle_id AND rental_id <> p_rental_id AND status = 'Active'
    ) THEN
        RETURN jsonb_build_object('success', FALSE, 'message', 'Kendaraan masih digunakan pada transaksi Active lain yang belum dikembalikan.');
    END IF;

    UPDATE public.rentals SET status = 'Active' WHERE rental_id = p_rental_id;
    PERFORM public.fn_sinkronkan_status_kendaraan(v_vehicle_id);

    IF v_driver_id > 0 THEN
        PERFORM public.fn_sinkronkan_status_sopir(v_driver_id);
    END IF;

    RETURN jsonb_build_object('success', TRUE);
END;
$$;

CREATE OR REPLACE FUNCTION public.rpc_detail_cetak_struk(p_rental_id INT)
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_result JSONB;
BEGIN
    PERFORM public.fn_require_active_user();

    SELECT COALESCE(jsonb_agg(row_to_json(t)), '[]'::jsonb) INTO v_result
    FROM (
        SELECT r.rental_code, r.start_date, r.end_date, r.duration_days, r.daily_rate_snapshot,
               COALESCE(r.driver_fee_per_day, 0) AS driver_fee_per_day, COALESCE(d.full_name, '') AS driver_name,
               COALESCE(r.promo_code, '') AS promo_code, COALESCE(r.discount_amount, 0) AS discount_amount,
               r.total_rent_cost, r.dp_paid, r.remaining_balance, r.status, COALESCE(r.notes, '') AS notes,
               GREATEST(COALESCE((SELECT SUM(p.amount) FROM public.payments p WHERE p.rental_id = r.rental_id), 0), r.dp_paid) AS total_paid_actual,
               c.full_name AS customer_name,
               COALESCE(r.collateral_type, 'KTP Asli (Dititipkan di Toko)') AS collateral_type,
               c.phone_number, COALESCE(c.address, '-') AS customer_address,
               v.plate_number, v.brand, v.model, v.category, v.manufacture_year, v.transmission, v.late_fee_per_day,
               COALESCE(u.full_name, 'Petugas Operasional') AS officer_name,
               rt.return_id, rt.actual_return_date, COALESCE(rt.late_days, 0) AS late_days,
               COALESCE(rt.late_fee, 0) AS late_fee, COALESCE(rt.damage_fee, 0) AS damage_fee,
               COALESCE(rt.vehicle_condition, '-') AS vehicle_condition,
               COALESCE(rt.final_settled_amount, 0) AS final_settled_amount
        FROM public.rentals r
        INNER JOIN public.customers c ON r.customer_id = c.customer_id
        INNER JOIN public.vehicles v ON r.vehicle_id = v.vehicle_id
        LEFT JOIN public.drivers d ON r.driver_id = d.driver_id
        LEFT JOIN public.users u ON r.user_id = u.user_id
        LEFT JOIN public.returns rt ON r.rental_id = rt.rental_id
        WHERE r.rental_id = p_rental_id
        LIMIT 1
    ) t;

    RETURN v_result;
END;
$$;

CREATE OR REPLACE FUNCTION public.rpc_detail_whatsapp_sewa(p_rental_id INT)
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_result JSONB;
BEGIN
    PERFORM public.fn_require_active_user();

    SELECT COALESCE(jsonb_agg(row_to_json(t)), '[]'::jsonb) INTO v_result
    FROM (
        SELECT r.rental_code, r.start_date, r.end_date, r.total_rent_cost,
               r.dp_paid, r.remaining_balance, r.status,
               c.full_name, COALESCE(c.phone_number, '') AS phone_number,
               v.plate_number, v.brand, v.model
        FROM public.rentals r
        INNER JOIN public.customers c ON r.customer_id = c.customer_id
        INNER JOIN public.vehicles v ON r.vehicle_id = v.vehicle_id
        WHERE r.rental_id = p_rental_id
        LIMIT 1
    ) t;

    RETURN v_result;
END;
$$;

CREATE OR REPLACE FUNCTION public.rpc_jadwal_armada_unit(p_cari TEXT DEFAULT '', p_kategori TEXT DEFAULT '')
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_cari TEXT := TRIM(COALESCE(p_cari, ''));
    v_kat TEXT := TRIM(COALESCE(p_kategori, ''));
    v_result JSONB;
BEGIN
    PERFORM public.fn_require_active_user();

    SELECT COALESCE(jsonb_agg(row_to_json(t)), '[]'::jsonb) INTO v_result
    FROM (
        SELECT vehicle_id, plate_number, (brand || ' ' || model) AS unit_name, category, status
        FROM public.vehicles
        WHERE (v_cari = '' OR plate_number ILIKE '%' || v_cari || '%' OR brand ILIKE '%' || v_cari || '%' OR model ILIKE '%' || v_cari || '%')
          AND (v_kat = '' OR category = v_kat)
        ORDER BY CASE status WHEN 'Available' THEN 1 WHEN 'Reserved' THEN 2 WHEN 'Rented' THEN 3 WHEN 'Maintenance' THEN 4 ELSE 5 END ASC,
                 category ASC, plate_number ASC
    ) t;

    RETURN v_result;
END;
$$;

CREATE OR REPLACE FUNCTION public.rpc_jadwal_armada_blok(p_tgl_awal DATE, p_tgl_akhir DATE)
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_result JSONB;
BEGIN
    PERFORM public.fn_require_active_user();

    SELECT COALESCE(jsonb_agg(row_to_json(t)), '[]'::jsonb) INTO v_result
    FROM (
        SELECT r.rental_id, r.vehicle_id, r.rental_code, c.full_name AS customer_name,
               (v.plate_number || ' - ' || v.brand || ' ' || v.model) AS vehicle_label,
               r.start_date, r.end_date, r.remaining_balance, r.status
        FROM public.rentals r
        INNER JOIN public.customers c ON r.customer_id = c.customer_id
        INNER JOIN public.vehicles v ON r.vehicle_id = v.vehicle_id
        WHERE r.status IN ('Reserved', 'Active')
          AND r.start_date <= p_tgl_akhir
          AND r.end_date >= p_tgl_awal
        ORDER BY r.start_date ASC, r.rental_id ASC
    ) t;

    RETURN v_result;
END;
$$;

CREATE OR REPLACE FUNCTION public.rpc_detail_jadwal_sewa(p_rental_id INT)
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_result JSONB;
BEGIN
    PERFORM public.fn_require_active_user();

    SELECT COALESCE(jsonb_agg(row_to_json(t)), '[]'::jsonb) INTO v_result
    FROM (
        SELECT r.rental_id, r.rental_code, r.start_date, r.end_date, r.duration_days,
               r.total_rent_cost, r.remaining_balance, r.status, COALESCE(r.notes, '') AS notes,
               COALESCE(r.promo_code, '') AS promo_code, COALESCE(r.discount_amount, 0) AS discount_amount,
               COALESCE(r.driver_fee_per_day, 0) AS driver_fee_per_day, COALESCE(d.full_name, '') AS driver_name,
               GREATEST(COALESCE((SELECT SUM(p.amount) FROM public.payments p WHERE p.rental_id = r.rental_id), 0), r.dp_paid) AS total_paid_actual,
               c.full_name, c.phone_number, v.plate_number, v.brand, v.model
        FROM public.rentals r
        INNER JOIN public.customers c ON r.customer_id = c.customer_id
        INNER JOIN public.vehicles v ON r.vehicle_id = v.vehicle_id
        LEFT JOIN public.drivers d ON r.driver_id = d.driver_id
        WHERE r.rental_id = p_rental_id
        LIMIT 1
    ) t;

    RETURN v_result;
END;
$$;

CREATE OR REPLACE FUNCTION public.rpc_info_maintenance_unit(p_vehicle_id INT)
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_result JSONB;
BEGIN
    PERFORM public.fn_require_active_user();

    SELECT COALESCE(jsonb_agg(row_to_json(t)), '[]'::jsonb) INTO v_result
    FROM (
        SELECT title,
               COALESCE(vendor_or_workshop, '-') AS bengkel,
               expense_date,
               COALESCE(notes, '') AS notes
        FROM public.operational_expenses
        WHERE vehicle_id = p_vehicle_id
          AND expense_category = 'Servis Kendaraan'
          AND maintenance_status = 'Dalam Proses'
        ORDER BY expense_date DESC, expense_id DESC
        LIMIT 1
    ) t;

    RETURN v_result;
END;
$$;

-- 5.8 Operasional & Perawatan
CREATE OR REPLACE FUNCTION public.rpc_daftar_operasional(p_cari TEXT DEFAULT '', p_kategori TEXT DEFAULT '')
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_cari TEXT := TRIM(COALESCE(p_cari, ''));
    v_kat TEXT := TRIM(COALESCE(p_kategori, ''));
    v_is_admin BOOLEAN;
    v_result JSONB;
BEGIN
    PERFORM public.fn_require_active_user();
    v_is_admin := public.fn_is_admin();

    SELECT COALESCE(jsonb_agg(row_to_json(t)), '[]'::jsonb) INTO v_result
    FROM (
        SELECT o.expense_id, o.vehicle_id, o.expense_date, o.expense_category,
               CASE WHEN v.vehicle_id IS NOT NULL THEN (v.plate_number || ' - ' || v.brand || ' ' || v.model) ELSE '-' END AS vehicle_info,
               o.title, o.vendor_or_workshop, o.amount, o.maintenance_status
        FROM public.operational_expenses o
        LEFT JOIN public.vehicles v ON o.vehicle_id = v.vehicle_id
        WHERE (v_cari = '' OR o.title ILIKE '%' || v_cari || '%' OR o.vendor_or_workshop ILIKE '%' || v_cari || '%' OR COALESCE(v.plate_number, '') ILIKE '%' || v_cari || '%')
          AND (
              (NOT v_is_admin AND o.expense_category = 'Servis Kendaraan')
              OR (v_is_admin AND (v_kat = '' OR o.expense_category = v_kat))
          )
        ORDER BY o.expense_date DESC, o.expense_id DESC
    ) t;

    RETURN v_result;
END;
$$;

CREATE OR REPLACE FUNCTION public.rpc_dropdown_kendaraan_operasional()
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_result JSONB;
BEGIN
    PERFORM public.fn_require_active_user();

    SELECT COALESCE(jsonb_agg(row_to_json(t)), '[]'::jsonb) INTO v_result
    FROM (
        SELECT vehicle_id,
               (plate_number || ' - ' || brand || ' ' || model || ' [' || status || ']') AS display_name
        FROM public.vehicles
        ORDER BY plate_number ASC
    ) t;

    RETURN v_result;
END;
$$;

CREATE OR REPLACE FUNCTION public.rpc_simpan_operasional(
    p_vehicle_id INT,
    p_category TEXT,
    p_title TEXT,
    p_vendor TEXT,
    p_amount NUMERIC,
    p_expense_date DATE,
    p_maintenance_status TEXT,
    p_notes TEXT
)
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_user_id INT;
    v_is_admin BOOLEAN;
    v_kat TEXT := TRIM(COALESCE(p_category, 'Servis Kendaraan'));
    v_is_servis BOOLEAN;
    v_stat_servis TEXT;
    v_stat_unit TEXT;
    v_plat_unit TEXT;
BEGIN
    v_user_id := public.fn_require_active_user();
    v_is_admin := public.fn_is_admin();

    IF NOT v_is_admin AND LOWER(v_kat) <> 'servis kendaraan' THEN
        RAISE EXCEPTION 'Petugas hanya diizinkan mencatat kategori Servis Kendaraan.';
    END IF;

    v_is_servis := (LOWER(v_kat) = 'servis kendaraan');
    v_stat_servis := CASE WHEN v_is_servis THEN TRIM(COALESCE(p_maintenance_status, 'Dalam Proses')) ELSE 'Selesai' END;

    IF v_is_servis AND COALESCE(p_vehicle_id, 0) > 0 AND LOWER(v_stat_servis) = 'dalam proses' THEN
        SELECT status, plate_number INTO v_stat_unit, v_plat_unit
        FROM public.vehicles
        WHERE vehicle_id = p_vehicle_id
        LIMIT 1;

        IF LOWER(COALESCE(v_stat_unit, '')) = 'rented' OR EXISTS (
            SELECT 1 FROM public.rentals WHERE vehicle_id = p_vehicle_id AND status = 'Active'
        ) THEN
            RETURN jsonb_build_object(
                'success', FALSE,
                'code', 'VEHICLE_RENTED',
                'plate_number', COALESCE(v_plat_unit, ''),
                'message', 'Kendaraan ' || COALESCE(v_plat_unit, '') || ' saat ini sedang berstatus Rented (disewa pelanggan).' || E'\n' ||
                           'Selesaikan pengembalian unit terlebih dahulu atau pilih status servis ''Selesai''.'
            );
        END IF;

        IF EXISTS (
            SELECT 1 FROM public.rentals
            WHERE vehicle_id = p_vehicle_id
              AND status = 'Reserved'
              AND start_date <= p_expense_date AND end_date >= p_expense_date
        ) THEN
            RETURN jsonb_build_object(
                'success', FALSE,
                'code', 'VEHICLE_RESERVED',
                'plate_number', COALESCE(v_plat_unit, ''),
                'message', 'Kendaraan ' || COALESCE(v_plat_unit, '') || ' memiliki jadwal booking Reserved pada tanggal servis tersebut.' || E'\n' ||
                           'Sesuaikan jadwal reservasi terlebih dahulu atau pilih status servis ''Selesai''.'
            );
        END IF;
    END IF;

    INSERT INTO public.operational_expenses (
        vehicle_id, user_id, expense_category, title, vendor_or_workshop,
        amount, expense_date, maintenance_status, notes
    )
    VALUES (
        CASE WHEN v_is_servis AND COALESCE(p_vehicle_id, 0) > 0 THEN p_vehicle_id ELSE NULL END,
        v_user_id,
        v_kat,
        TRIM(p_title),
        TRIM(p_vendor),
        p_amount,
        p_expense_date,
        v_stat_servis,
        TRIM(COALESCE(p_notes, ''))
    );

    IF v_is_servis AND COALESCE(p_vehicle_id, 0) > 0 AND LOWER(v_stat_servis) = 'dalam proses' THEN
        PERFORM public.fn_sinkronkan_status_kendaraan(p_vehicle_id);
    END IF;

    RETURN jsonb_build_object('success', TRUE);
END;
$$;

CREATE OR REPLACE FUNCTION public.rpc_selesai_servis(p_expense_id INT, p_vehicle_id INT)
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
BEGIN
    PERFORM public.fn_require_active_user();

    UPDATE public.operational_expenses
    SET maintenance_status = 'Selesai'
    WHERE expense_id = p_expense_id;

    IF COALESCE(p_vehicle_id, 0) > 0 THEN
        PERFORM public.fn_sinkronkan_status_kendaraan(p_vehicle_id);
    END IF;

    RETURN jsonb_build_object('success', TRUE);
END;
$$;

CREATE OR REPLACE FUNCTION public.rpc_hapus_operasional(p_expense_id INT)
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_kat TEXT := '';
    v_stat_servis TEXT := '';
BEGIN
    PERFORM public.fn_require_admin();

    SELECT LOWER(COALESCE(expense_category, '')), LOWER(COALESCE(maintenance_status, ''))
    INTO v_kat, v_stat_servis
    FROM public.operational_expenses
    WHERE expense_id = p_expense_id
    LIMIT 1;

    IF v_kat = 'servis kendaraan' AND v_stat_servis = 'dalam proses' THEN
        RAISE EXCEPTION 'Catatan servis yang masih Dalam Proses tidak dapat dihapus. Selesaikan servis terlebih dahulu.';
    END IF;

    DELETE FROM public.operational_expenses WHERE expense_id = p_expense_id;
    RETURN jsonb_build_object('success', TRUE);
END;
$$;

-- 5.9 Laporan Keuangan (Admin Only)
CREATE OR REPLACE FUNCTION public.rpc_ringkasan_laporan(p_dari DATE, p_sampai DATE)
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_total_masuk NUMERIC(14,2) := 0;
    v_jml_masuk INT := 0;
    v_total_keluar NUMERIC(14,2) := 0;
    v_jml_keluar INT := 0;
    v_result JSONB;
BEGIN
    PERFORM public.fn_require_admin();

    SELECT COALESCE(SUM(amount), 0), COUNT(*)::INT
    INTO v_total_masuk, v_jml_masuk
    FROM public.payments
    WHERE payment_date::DATE >= p_dari AND payment_date::DATE <= p_sampai;

    SELECT COALESCE(SUM(amount), 0), COUNT(*)::INT
    INTO v_total_keluar, v_jml_keluar
    FROM public.operational_expenses
    WHERE expense_date >= p_dari AND expense_date <= p_sampai;

    SELECT COALESCE(jsonb_agg(row_to_json(t)), '[]'::jsonb) INTO v_result
    FROM (
        SELECT v_total_masuk AS total_pemasukan,
               v_jml_masuk AS jumlah_pemasukan,
               v_total_keluar AS total_pengeluaran,
               v_jml_keluar AS jumlah_pengeluaran
    ) t;

    RETURN v_result;
END;
$$;

CREATE OR REPLACE FUNCTION public.rpc_tabel_laporan(p_jenis TEXT, p_dari DATE, p_sampai DATE)
RETURNS JSONB
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
DECLARE
    v_result JSONB;
BEGIN
    PERFORM public.fn_require_admin();

    IF p_jenis = 'Rekap Pendapatan Sewa' THEN
        SELECT COALESCE(jsonb_agg(row_to_json(t)), '[]'::jsonb) INTO v_result
        FROM (
            SELECT p.payment_date::DATE AS report_date,
                   r.rental_code,
                   c.full_name AS customer_name,
                   (v.plate_number || ' - ' || v.brand || ' ' || v.model) AS vehicle_info,
                   p.payment_type,
                   p.payment_method,
                   p.amount
            FROM public.payments p
            INNER JOIN public.rentals r ON p.rental_id = r.rental_id
            INNER JOIN public.customers c ON r.customer_id = c.customer_id
            INNER JOIN public.vehicles v ON r.vehicle_id = v.vehicle_id
            WHERE p.payment_date::DATE >= p_dari AND p.payment_date::DATE <= p_sampai
            ORDER BY p.payment_date DESC, p.payment_id DESC
        ) t;
    ELSIF p_jenis = 'Rekap Pengeluaran & Servis' THEN
        SELECT COALESCE(jsonb_agg(row_to_json(t)), '[]'::jsonb) INTO v_result
        FROM (
            SELECT o.expense_date AS report_date,
                   o.expense_category,
                   CASE WHEN v.vehicle_id IS NOT NULL THEN (v.plate_number || ' - ' || v.brand || ' ' || v.model) ELSE '-' END AS vehicle_info,
                   o.title,
                   o.vendor_or_workshop,
                   o.amount
            FROM public.operational_expenses o
            LEFT JOIN public.vehicles v ON o.vehicle_id = v.vehicle_id
            WHERE o.expense_date >= p_dari AND o.expense_date <= p_sampai
            ORDER BY o.expense_date DESC, o.expense_id DESC
        ) t;
    ELSE
        SELECT COALESCE(jsonb_agg(row_to_json(t)), '[]'::jsonb) INTO v_result
        FROM (
            SELECT ret.actual_return_date AS report_date,
                   r.rental_code,
                   c.full_name AS customer_name,
                   (v.plate_number || ' - ' || v.brand || ' ' || v.model) AS vehicle_info,
                   ret.late_days,
                   ret.late_fee,
                   ret.damage_fee,
                   ret.final_settled_amount
            FROM public.returns ret
            INNER JOIN public.rentals r ON ret.rental_id = r.rental_id
            INNER JOIN public.customers c ON r.customer_id = c.customer_id
            INNER JOIN public.vehicles v ON r.vehicle_id = v.vehicle_id
            WHERE ret.actual_return_date >= p_dari AND ret.actual_return_date <= p_sampai
            ORDER BY ret.actual_return_date DESC, ret.return_id DESC
        ) t;
    END IF;

    RETURN v_result;
END;
$$;

-- Kunci eksekusi seluruh fungsi hanya untuk pengguna authenticated (tolak anon/public)
REVOKE EXECUTE ON ALL FUNCTIONS IN SCHEMA public FROM public, anon;
GRANT EXECUTE ON ALL FUNCTIONS IN SCHEMA public TO authenticated;

COMMIT;
