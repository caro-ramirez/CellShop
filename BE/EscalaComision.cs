namespace BE_H
{
    public class EscalaComision
    {
        public int idTramo { get; set; }
        public int montoDesde { get; set; }
        public int? montoHasta { get; set; }  // null = sin tope superior
        public int porcentaje { get; set; }
    }
}