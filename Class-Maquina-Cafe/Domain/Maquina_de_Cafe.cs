namespace Class_Maquina_Cafe.Domain
{
    public class Maquina_de_Cafe
    {
        public const int OZ_PEQUENO = 3;
        public const int OZ_MEDIANO = 5;
        public const int OZ_GRANDE = 7;

        private Cafetera? _cafetera;
        private Vaso? _vasosPequeno;
        private Vaso? _vasosMediano;
        private Vaso? _vasosGrande;
        private Azucarero? _azucarero;

        public Maquina_de_Cafe() { }
        public Maquina_de_Cafe(Cafetera cafetera, Vaso vasosPequenos, Vaso vasosMedianos, Vaso vasosGrandes, Azucarero azucarero) 
        {
            this._cafetera = cafetera;
            this._vasosPequeno = vasosPequenos;
            this._vasosMediano = vasosMedianos;
            this._vasosGrande = vasosGrandes;
            this._azucarero = azucarero;
        }

        // ── Setters ───────────────────────────────────────────────────────
        public void setCafetera(Cafetera c) => _cafetera = c;
        public void setVasosPequeno(Vaso v) => _vasosPequeno = v;
        public void setVasosMediano(Vaso v) => _vasosMediano = v;
        public void setVasosGrande(Vaso v) => _vasosGrande = v;
        public void setAzucarero(Azucarero a) => _azucarero = a;

        // ── Getters ───────────────────────────────────────────────────────
        public Cafetera getCafetera() => _cafetera!;
        public Vaso getVasosPequeno() => _vasosPequeno!;
        public Vaso getVasosMediano() => _vasosMediano!;
        public Vaso getVasosGrande() => _vasosGrande!;
        public Azucarero getAzucarero() => _azucarero!;

        public Vaso? getTipoDeVaso(string? tipoDeVaso)
        {
            return tipoDeVaso?.ToLower() switch
            {
                "pequeno" => _vasosPequeno,
                "mediano" => _vasosMediano,
                "grande" => _vasosGrande,
                _ => null
            };
        }

        public string getVasoDeCafe(Vaso vaso, int cantidadDeVasos, int cantidadDeAzucar)
        {
            if (vaso.getCantidadVasos() < cantidadDeVasos)
                return "No hay Vasos";

            if (!_cafetera!.hasCafe(vaso.getContenido()))
                return "No hay Cafe";

            if (!_azucarero!.hasAzucar(cantidadDeAzucar))
                return "No hay Azucar";

            vaso.giveVasos(cantidadDeVasos);
            _cafetera.giveCafe(vaso.getContenido());
            _azucarero.giveAzucar(cantidadDeAzucar);

            return "Felicitaciones";
        }
    }
}