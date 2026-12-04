namespace ZakladInterface.Tridy
{
    public interface IZarizeni
    {
        bool JeZapnuto { get; set; }

        void Zapni();

        void Vypni();
    }
}
