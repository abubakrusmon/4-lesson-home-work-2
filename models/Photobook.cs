namespace models;

public class Photobook
{
    private int numpages {get;set;}

    public Photobook()
    {
        numpages = 16;
    }

    public Photobook(int numpages)
    {
        this.numpages = numpages;
    }

    public int Getnumberpages()
    {
        return numpages;
    }
}