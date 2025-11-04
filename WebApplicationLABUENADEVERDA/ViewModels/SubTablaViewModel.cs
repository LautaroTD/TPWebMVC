using System.Collections.Generic;

namespace WebApplicationLABUENADEVERDA.Models
{
    public class SubTablaViewModel<T>
    {
        public string NombreGrupo { get; set; }
        public List<T> RegistrosPagina { get; set; }
        public int PaginaActual { get; set; }
        public int TotalPaginas { get; set; }
    }
}