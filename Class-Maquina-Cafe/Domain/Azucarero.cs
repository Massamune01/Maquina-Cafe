namespace Class_Maquina_Cafe.Domain
{
    public class Azucarero
    {
        private int cantidadDeAzucar;

        public Azucarero(int cantidadAzucar)
        {
            this.cantidadDeAzucar = cantidadAzucar;
        }

        public void setCantidadDeAzucar(int cantidadAzucar)
        {
            this.cantidadDeAzucar += cantidadAzucar;
        }

        public int getCantidadDeAzucar()
        {
            return this.cantidadDeAzucar;
        }

        public bool hasAzucar(int azucar)
        {
            return this.cantidadDeAzucar >= azucar;
        }

        public void giveAzucar(int azucar)
        {
            this.cantidadDeAzucar -= azucar;
        }
    }
}