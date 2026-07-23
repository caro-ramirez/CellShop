namespace BE_H
{
    public class LiquidacionComision
    {
        public int idLiquidacion { get; set; }
        public string usuario { get; set; }
        public string periodo { get; set; }        // "YYYY-MM"
        public int totalVendido { get; set; }
        public int porcentaje { get; set; }
        public int montoComision { get; set; }
        public string estado { get; set; }
        public string fechaGeneracion { get; set; }
        public string fechaPago { get; set; }
    }
}