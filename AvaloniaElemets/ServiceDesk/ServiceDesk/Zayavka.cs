namespace ServiceDesk;

public class Zayavka
{
    public int Number { get; set; }
    public string Client { get; set; }
    public string Status { get; set; }
    public int Progress { get; set; }

    public Zayavka()
    {
        Client = "";
        Status = "";
    }
}