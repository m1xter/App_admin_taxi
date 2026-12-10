namespace Core.Domain.Enums;

/// <summary>Rol de acceso al sistema (RBAC). Independiente del rol operativo de <see cref="PersonRole"/>.</summary>
public enum SystemRole
{
    /// <summary>Administrador: lectura y mutaciones.</summary>
    Admin,

    /// <summary>Empleado: solo lectura.</summary>
    Employee
}

/// <summary>Rol que una persona cumple dentro de la línea de taxi.</summary>
public enum PersonRole
{
    /// <summary>Socio propietario de una o más unidades.</summary>
    Partner,

    /// <summary>Conductor (avance) que opera una unidad.</summary>
    Driver,

    /// <summary>Persona que es socio y conductor a la vez.</summary>
    Both
}

/// <summary>Estado operativo de una unidad vehicular.</summary>
public enum OperationalStatus
{
    /// <summary>Unidad habilitada para operar y recibir asignaciones.</summary>
    Active,

    /// <summary>Unidad detenida temporalmente por mantenimiento.</summary>
    UnderMaintenance,

    /// <summary>Unidad suspendida por la administración (morosidad o documentación).</summary>
    Suspended,

    /// <summary>Unidad retirada definitivamente. Es un estado terminal.</summary>
    OutOfService
}

/// <summary>Estado de una cuota o cobro.</summary>
public enum FeeStatus
{
    /// <summary>Aún no se ha pagado y no ha vencido.</summary>
    Pending,

    /// <summary>Pagada por completo.</summary>
    Paid,

    /// <summary>Superó su fecha límite sin pago.</summary>
    Overdue,

    /// <summary>Anulada con motivo. Es un estado terminal.</summary>
    Cancelled
}

/// <summary>Concepto por el cual se genera una cuota.</summary>
public enum FeeConcept
{
    /// <summary>Cuota mensual de puesto por pertenecer a la línea.</summary>
    SeatFee,

    /// <summary>Cobro eventual de ayuda solidaria a un compañero.</summary>
    SolidarityAid,

    /// <summary>Cobro eventual extraordinario por un motivo puntual.</summary>
    ExtraordinaryFee
}

/// <summary>Moneda en la que se registra una operación.</summary>
public enum Currency
{
    /// <summary>Dólares estadounidenses.</summary>
    USD,

    /// <summary>Bolívares venezolanos.</summary>
    VES
}

/// <summary>Método utilizado para pagar o cobrar.</summary>
public enum PaymentMethod
{
    /// <summary>Efectivo.</summary>
    Cash,

    /// <summary>Transferencia bancaria.</summary>
    Transfer,

    /// <summary>Pago móvil.</summary>
    MobilePayment
}

/// <summary>Estado de un gasto operativo.</summary>
public enum ExpenseStatus
{
    /// <summary>Gasto vigente.</summary>
    Registered,

    /// <summary>Gasto anulado con motivo.</summary>
    Cancelled
}

/// <summary>Categoría fija en la que se clasifica un gasto operativo.</summary>
public enum ExpenseCategory
{
    /// <summary>Servicios básicos (electricidad, agua, internet).</summary>
    Utilities,

    /// <summary>Papelería y útiles de oficina.</summary>
    Stationery,

    /// <summary>Mantenimiento de la oficina y del equipo de radio.</summary>
    OfficeRadioMaintenance,

    /// <summary>Honorarios administrativos.</summary>
    AdministrativeFees,

    /// <summary>Ayudas sociales.</summary>
    SocialAid,

    /// <summary>Impuestos y tasas.</summary>
    Taxes
}
