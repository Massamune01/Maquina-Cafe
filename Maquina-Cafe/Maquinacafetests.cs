using Class_Maquina_Cafe.Domain;
using Xunit;

namespace Class_Maquina_Cafe.Tests
{

    // ─── TestVaso ─────────────────────────────────────────────────
    public class TestVaso
    {
        [Fact]
        public void deberiaDevolverVerdaderoSiExistenVasos()
        {
            Vaso vasosPequenos = new Vaso(2, 10);

            bool resultado = vasosPequenos.hasVasos(1);

            Assert.Equal(true, resultado);
        }

        [Fact]
        public void deberiaDevolverFalsoSiNoExistenVasos()
        {
            Vaso vasosPequenos = new Vaso(1, 10);

            bool resultado = vasosPequenos.hasVasos(2);

            Assert.Equal(false, resultado);
        }

        [Fact]
        public void deberiaRestarCantidadDeVaso()
        {
            Vaso vasosPequenos = new Vaso(5, 10);

            vasosPequenos.giveVasos(1);

            Assert.Equal(4, vasosPequenos.getCantidadVasos());
        }
    }

    // ─── TestCafetera ─────────────────────────────────────────────
    public class TestCafetera
    {
        [Fact]
        public void deberiaDevolverVerdaderoSiExisteCafe()
        {
            Cafetera cafetera = new Cafetera(10);

            bool resultado = cafetera.hasCafe(5);

            Assert.Equal(true, resultado);
        }

        [Fact]
        public void deberiaDevolverFalsoSiNoExisteCafe()
        {
            Cafetera cafetera = new Cafetera(10);

            bool resultado = cafetera.hasCafe(11);

            Assert.Equal(false, resultado);
        }

        [Fact]
        public void deberiaRestarcafeAlaCafetera()
        {
            Cafetera cafetera = new Cafetera(10);

            cafetera.giveCafe(7);

            Assert.Equal(3, cafetera.getCantidadCafe());
        }
    }

    // ─── TestAzucarero ────────────────────────────────────────────
    public class TestAzucarero
    {
        // @Before equivalente en xUnit: campo inicializado en el constructor
        private readonly Azucarero azuquero;

        public TestAzucarero()
        {
            azuquero = new Azucarero(10);
        }

        [Fact]
        public void deberiadevolverVerdaderoSiHaySuficienteAzucarEnElAzuquero()
        {
            bool resultado = azuquero.hasAzucar(5);
            Assert.Equal(true, resultado);

            resultado = azuquero.hasAzucar(10);
            Assert.Equal(true, resultado);
        }

        [Fact]
        public void deberiadevolverFalsoPorqueNoHaySuficienteAzucarEnElAzuquero()
        {
            bool resultado = azuquero.hasAzucar(15);

            Assert.Equal(false, resultado);
        }

        [Fact]
        public void deberiaRestarAzucarAlAzuquero()
        {
            azuquero.giveAzucar(5);
            Assert.Equal(5, azuquero.getCantidadDeAzucar());

            azuquero.giveAzucar(2);
            Assert.Equal(3, azuquero.getCantidadDeAzucar());
        }
    }

    // ─── TestMaquinaDeCafe ────────────────────────────────────────
    public class TestMaquinaDeCafe
    {
        // Campos de instancia (equivalente a los campos de clase en JUnit)
        private Cafetera cafetera;
        private Vaso vasosPequeno;
        private Vaso vasosMediano;
        private Vaso vasosGrande;
        private Azucarero azucarero;
        private Maquina_de_Cafe maquinaDeCafe;

        // @Before → constructor de xUnit (se ejecuta antes de cada test)
        public TestMaquinaDeCafe()
        {
            cafetera = new Cafetera(50);
            vasosPequeno = new Vaso(5, 10);
            vasosMediano = new Vaso(5, 20);
            vasosGrande = new Vaso(5, 30);
            azucarero = new Azucarero(20);

            maquinaDeCafe = new Maquina_de_Cafe();
            maquinaDeCafe.setCafetera(cafetera);
            maquinaDeCafe.setVasosPequeno(vasosPequeno);
            maquinaDeCafe.setVasosMediano(vasosMediano);
            maquinaDeCafe.setVasosGrande(vasosGrande);
            maquinaDeCafe.setAzucarero(azucarero);
        }

        [Fact]
        public void deberiaDevolverUnVasoPequeno()
        {
            Vaso vaso = maquinaDeCafe.getTipoDeVaso("pequeno")!;

            Assert.Equal(maquinaDeCafe.getVasosPequeno(), vaso);
        }

        [Fact]
        public void deberiaDevolverUnVasoMediano()
        {
            // PDF crea nueva instancia sin setUp — igual lo hacemos aquí
            Maquina_de_Cafe maquinaDeCafe = new Maquina_de_Cafe();

            Vaso vaso = maquinaDeCafe.getTipoDeVaso("mediano")!;

            Assert.Equal(maquinaDeCafe.getVasosMediano(), vaso);
        }

        [Fact]
        public void deberiaDevolverUnVasoGrande()
        {
            Vaso vaso = maquinaDeCafe.getTipoDeVaso("grande")!;

            Assert.Equal(maquinaDeCafe.getVasosGrande(), vaso);
        }

        [Fact]
        public void deberiaDevolverNoHayVasos()
        {
            Vaso vaso = maquinaDeCafe.getTipoDeVaso("pequeno")!;

            string resultado = maquinaDeCafe.getVasoDeCafe(vaso, 10, 2);

            Assert.Equal("No hay Vasos", resultado);
        }

        [Fact]
        public void deberiaDevolverNoHayCafe()
        {
            cafetera = new Cafetera(5);
            maquinaDeCafe.setCafetera(cafetera);

            Vaso vaso = maquinaDeCafe.getTipoDeVaso("pequeno")!;

            string resultado = maquinaDeCafe.getVasoDeCafe(vaso, 1, 2);

            Assert.Equal("No hay Cafe", resultado);
        }

        [Fact]
        public void deberiaDevolverNoHayAzucar()
        {
            azucarero = new Azucarero(2);
            maquinaDeCafe.setAzucarero(azucarero);

            Vaso vaso = maquinaDeCafe.getTipoDeVaso("pequeno")!;

            string resultado = maquinaDeCafe.getVasoDeCafe(vaso, 1, 3);

            Assert.Equal("No hay Azucar", resultado);
        }

        [Fact]
        public void deberiaRestarCafe()
        {
            Vaso vaso = maquinaDeCafe.getTipoDeVaso("pequeno")!;

            maquinaDeCafe.getVasoDeCafe(vaso, 1, 3);

            int resultado = maquinaDeCafe.getCafetera().getCantidadCafe();

            // cafetera=50, vasoPequeno.contenido=10 → 50-10 = 40
            Assert.Equal(40, resultado);
        }

        [Fact]
        public void deberiaRestarVaso()
        {
            Vaso vaso = maquinaDeCafe.getTipoDeVaso("pequeno")!;

            maquinaDeCafe.getVasoDeCafe(vaso, 1, 3);

            int resultado = maquinaDeCafe.getVasosPequeno().getCantidadVasos();

            // vasosPequeno=5 → 5-1 = 4
            Assert.Equal(4, resultado);
        }

        [Fact]
        public void deberiaRestarAzucar()
        {
            Vaso vaso = maquinaDeCafe.getTipoDeVaso("pequeno")!;

            maquinaDeCafe.getVasoDeCafe(vaso, 1, 3);

            int resultado = maquinaDeCafe.getAzucarero().getCantidadDeAzucar();

            // azucarero=20, pide 3 → 20-3 = 17
            Assert.Equal(17, resultado);
        }
    }
}