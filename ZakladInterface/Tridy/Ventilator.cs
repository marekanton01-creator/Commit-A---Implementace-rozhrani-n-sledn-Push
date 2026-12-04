namespace ZakladInterface.Tridy
{
    public class Ventilator : IZarizeni
    {
        public bool JeZapnuto { get; set; }

        public void Zapni()
        {
            JeZapnuto = true;
        }

        public void Vypni()
        {
            JeZapnuto = false;
        }
    }
}
