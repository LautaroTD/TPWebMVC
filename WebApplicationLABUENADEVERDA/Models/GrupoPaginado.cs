using System.Collections.Generic;
using WebApplicationLABUENADEVERDA.Models;

namespace WebApplicationLABUENADEVERDA.Models
{
    public class GrupoPaginado<T>
    {
        public string NombreGrupo { get; set; }
        public List<T> RegistrosPagina { get; set; }
        public int PaginaActual { get; set; }
        public int TotalPaginas { get; set; }
    }
}
