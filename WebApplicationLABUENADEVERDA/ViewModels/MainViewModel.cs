using System.Collections.Generic;

namespace WebApplicationLABUENADEVERDA.ViewModels
{
    public class MainViewModel
    {
        public List<string> Grupos { get; set; }
        public int PaginaActual { get; set; }
        public int TotalPaginas { get; set; }
    }
}