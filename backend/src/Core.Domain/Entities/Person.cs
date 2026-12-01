using Core.Domain.Common;
using Core.Domain.Enums;

namespace Core.Domain.Entities;

/// <summary>
/// Persona registrada en la línea. Una misma persona puede ser socio (propietario),
/// conductor (avance) o ambos.
/// </summary>
public class Person : BaseEntity
{
    // Constructor privado: EF Core lo usa para materializar; el resto del código debe usar Create.
    private Person()
    {
    }

    /// <summary>Cédula de identidad. Es única en el sistema.</summary>
    public string IdNumber { get; private set; } = string.Empty;

    /// <summary>Nombres y apellidos completos.</summary>
    public string FullName { get; private set; } = string.Empty;

    /// <summary>Teléfono de contacto.</summary>
    public string Phone { get; private set; } = string.Empty;

    /// <summary>Rol de la persona dentro de la línea.</summary>
    public PersonRole Role { get; private set; }

    /// <summary>Dirección de la fotografía, si existe.</summary>
    public string? PhotoUrl { get; private set; }

    /// <summary>Número de licencia de conducir. Obligatorio para conductores.</summary>
    public string? LicenseNumber { get; private set; }

    /// <summary>Grado de la licencia de conducir. Obligatorio para conductores.</summary>
    public string? LicenseGrade { get; private set; }

    /// <summary>Fecha de vencimiento de la licencia. Obligatoria para conductores.</summary>
    public DateOnly? LicenseExpiry { get; private set; }

    /// <summary>Fecha de vencimiento del certificado médico. Obligatoria para conductores.</summary>
    public DateOnly? MedicalCertificateExpiry { get; private set; }

    /// <summary>Indica si la persona puede conducir (rol Conductor o Ambos).</summary>
    public bool IsDriver => Role is PersonRole.Driver or PersonRole.Both;

    /// <summary>Indica si la persona puede ser propietaria de unidades (rol Socio o Ambos).</summary>
    public bool IsPartner => Role is PersonRole.Partner or PersonRole.Both;

    /// <summary>
    /// Crea una persona validando sus reglas: la cédula y el nombre son obligatorios y,
    /// si conduce, también los datos de licencia y certificado médico.
    /// </summary>
    /// <exception cref="ArgumentException">Si falta algún dato obligatorio.</exception>
    public static Person Create(
        string idNumber,
        string fullName,
        string phone,
        PersonRole role,
        string? photoUrl = null,
        string? licenseNumber = null,
        string? licenseGrade = null,
        DateOnly? licenseExpiry = null,
        DateOnly? medicalCertificateExpiry = null)
    {
        if (string.IsNullOrWhiteSpace(idNumber))
        {
            throw new ArgumentException("La cédula es obligatoria.");
        }

        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new ArgumentException("Los nombres y apellidos son obligatorios.");
        }

        var person = new Person
        {
            IdNumber = idNumber.Trim(),
            FullName = fullName.Trim(),
            Phone = phone.Trim(),
            Role = role,
            PhotoUrl = photoUrl
        };

        // Quien conduce debe tener la documentación completa registrada.
        if (person.IsDriver)
        {
            if (string.IsNullOrWhiteSpace(licenseNumber)
                || string.IsNullOrWhiteSpace(licenseGrade)
                || licenseExpiry is null
                || medicalCertificateExpiry is null)
            {
                throw new ArgumentException(
                    "El número de licencia, su grado y vencimiento, y el vencimiento del certificado médico son obligatorios para conductores.");
            }

            person.LicenseNumber = licenseNumber.Trim();
            person.LicenseGrade = licenseGrade.Trim();
            person.LicenseExpiry = licenseExpiry;
            person.MedicalCertificateExpiry = medicalCertificateExpiry;
        }

        return person;
    }

    /// <summary>Indica si la licencia está vigente a la fecha UTC indicada.</summary>
    public bool IsLicenseValid(DateTime nowUtc) =>
        LicenseExpiry is { } expiry && expiry >= VenezuelaDate.TodayUtc(nowUtc);

    /// <summary>Indica si el certificado médico está vigente a la fecha UTC indicada.</summary>
    public bool IsMedicalCertificateValid(DateTime nowUtc) =>
        MedicalCertificateExpiry is { } expiry && expiry >= VenezuelaDate.TodayUtc(nowUtc);
}
