using Microsoft.AspNetCore.Mvc.Rendering;

namespace HotelLosPatitos.Helpers;

public static class TipoHabitacionHelper
{
    public static string ObtenerNombre(int tipo) => tipo switch
    {
        1 => "Junior",
        2 => "Superior",
        3 => "Suite",
        _ => "Desconocido"
    };

    public static List<SelectListItem> ObtenerLista() =>
    [
        new SelectListItem { Value = "1", Text = "Junior" },
        new SelectListItem { Value = "2", Text = "Superior" },
        new SelectListItem { Value = "3", Text = "Suite" }
    ];
}
