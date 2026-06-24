namespace Class_Maquina_Cafe.Domain
{
    public class Vaso
    {
        private int cantidadVasos;
        private int contenido;

        public Vaso(int cantidadVasos, int contenido)
        {
            this.cantidadVasos = cantidadVasos;
            this.contenido = contenido;
        }

        public void setCantidadVasos(int cantidad)
        {
            this.cantidadVasos = cantidad;
        }

        public int getCantidadVasos() { return cantidadVasos; }

        public void setContenido(int contenidoT)
        {
            this.contenido = contenidoT;
        }

        public int getContenido()
        {
            return this.contenido;
        }

        public bool hasVasos(int cantidadVasos)
        {
            return this.cantidadVasos >= cantidadVasos;
        }

        public void giveVasos(int vasos)
        {
            this.cantidadVasos -= vasos;
        }
    }
}