namespace ApiComandero.Models
{
    public class ModelComandas
    {
        public class MensXcomanda
        {
            public string? descripcion { get; set; }
            public string? nombre { get; set; }
            public int nroMesa { get; set; }
            public int idSectorExped { get; set; }

        }

        public class MensPrueba
        {
           
        public string? descripcion { get; set; }            
        public string? iP { get; set; }
        public int cantSaltos { get; set; }
        public int cantSaltosCut { get; set; }
        public int margen { get; set; }
        public int anchoHoja { get; set; }

        }


        public class sectores
        {
            public int idSector { get; set; }
            public string? descSector { get; set; }
            public int combinaComandas { get; set; }
            public int idImpresora { get; set; }
            public string? ip { get; set; }
            public int cantSaltos { get; set; }
            public int cantSaltosCut { get; set; }
            public int margen { get; set; }
            public int anchoHoja { get; set; }
        }

        public class sectoresExped : List<sectores>
        {
        }

        public class comandaGustos
        {
            public string? descripcion { get; set; }

        }

        public class comandaPlatos
        {
            public float cant { get; set; }
            public string? idTipoConsumo { get; set; }
            public string? descripcion { get; set; }
            public int idSectorExped { get; set; }
            public int impCentralizada { get; set; }
            public string? obs { get; set; }
            public string? tamanio { get; set; }
            public bool esEntrada { get; set; }
            public List<comandaGustos>? gustos { get; set; }
        }

        public class comanda
        {
            public int nroMesa { get; set; }
            public int idMozo { get; set; }
            public string? nombreMozo { get; set; }
            public int comensales { get; set; }
            public DateTime fechaHora { get; set; }
            public List<comandaPlatos>? platos { get; set; }
        }

        public class paramComandas
        {
            public int idImpresoraComandaCentral { get; set; }
            public int concatenarGustos { get; set; }
            public int detallarPlatosEnCombina{ get; set; }
            public string? delimitadorEntrada1 { get; set; }
            public string? delimitadorEntrada2 { get; set; }
            public string? delimitadorEntrada3 { get; set; }
        }

        public class MesaCerrarMozo
        {
            public int nroMesa { get; set; }
        }
    }
}
