namespace ZakladInterface.Tridy
{
    public class Projektor : IZarizeni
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
