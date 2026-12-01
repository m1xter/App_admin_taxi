using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations
{
    /// <summary>
    /// Bloquea el acceso público a las tablas del esquema public.
    /// En Supabase, las tablas de public quedan expuestas por su API REST a los roles anon y authenticated.
    /// Esta migración activa RLS (sin políticas) y retira todos los privilegios de esos roles. El backend se
    /// conecta como propietario de las tablas (postgres), por lo que no se ve afectado.
    /// En un PostgreSQL común, donde esos roles no existen, solo se activa RLS y no falla.
    /// </summary>
    public partial class RestrictPublicApiAccess : Migration
    {
        // Activa RLS en las tablas del dominio y revoca privilegios a los roles públicos de Supabase si existen.
        // No se activa RLS en __EFMigrationsHistory: un usuario que no sea propietario dejaría de ver las
        // migraciones aplicadas y EF intentaría ejecutarlas de nuevo.
        private const string UpSql = """
            DO $$
            DECLARE
                tbl text;
                rol text;
            BEGIN
                FOREACH tbl IN ARRAY ARRAY['People', 'Vehicles', 'ExchangeRates', 'VehicleAssignments', 'Fees', 'OperatingExpenses']
                LOOP
                    EXECUTE format('ALTER TABLE public.%I ENABLE ROW LEVEL SECURITY', tbl);
                END LOOP;

                FOREACH rol IN ARRAY ARRAY['anon', 'authenticated']
                LOOP
                    IF EXISTS (SELECT 1 FROM pg_roles WHERE rolname = rol) THEN
                        FOREACH tbl IN ARRAY ARRAY['People', 'Vehicles', 'ExchangeRates', 'VehicleAssignments', 'Fees', 'OperatingExpenses', '__EFMigrationsHistory']
                        LOOP
                            EXECUTE format('REVOKE ALL ON TABLE public.%I FROM %I', tbl, rol);
                        END LOOP;

                        -- Evita que las tablas creadas por migraciones futuras queden abiertas por defecto.
                        EXECUTE format('ALTER DEFAULT PRIVILEGES IN SCHEMA public REVOKE ALL ON TABLES FROM %I', rol);
                    END IF;
                END LOOP;
            END
            $$;
            """;

        // Revierte los cambios: desactiva RLS y devuelve los privilegios por defecto de Supabase.
        private const string DownSql = """
            DO $$
            DECLARE
                tbl text;
                rol text;
            BEGIN
                FOREACH tbl IN ARRAY ARRAY['People', 'Vehicles', 'ExchangeRates', 'VehicleAssignments', 'Fees', 'OperatingExpenses']
                LOOP
                    EXECUTE format('ALTER TABLE public.%I DISABLE ROW LEVEL SECURITY', tbl);
                END LOOP;

                FOREACH rol IN ARRAY ARRAY['anon', 'authenticated']
                LOOP
                    IF EXISTS (SELECT 1 FROM pg_roles WHERE rolname = rol) THEN
                        FOREACH tbl IN ARRAY ARRAY['People', 'Vehicles', 'ExchangeRates', 'VehicleAssignments', 'Fees', 'OperatingExpenses', '__EFMigrationsHistory']
                        LOOP
                            EXECUTE format('GRANT ALL ON TABLE public.%I TO %I', tbl, rol);
                        END LOOP;

                        EXECUTE format('ALTER DEFAULT PRIVILEGES IN SCHEMA public GRANT ALL ON TABLES TO %I', rol);
                    END IF;
                END LOOP;
            END
            $$;
            """;

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(UpSql);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(DownSql);
        }
    }
}
