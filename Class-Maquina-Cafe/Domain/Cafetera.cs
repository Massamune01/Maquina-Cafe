namespace Class_Maquina_Cafe.Domain
{
    public class Cafetera
    {
        private int cantidadCafe;

        public Cafetera(int cantidadCafe)
        {
            this.cantidadCafe = cantidadCafe;
        }

        public void setCantidadCafe(int cafe)
        {
            this.cantidadCafe += cafe;
        }

        public int getCantidadCafe() { return cantidadCafe; }

        public bool hasCafe(int cafe)
        {
            return this.cantidadCafe >= cafe;
        }

        public void giveCafe(int cafe)
        {
            this.cantidadCafe -= cafe;
        }
    }
}