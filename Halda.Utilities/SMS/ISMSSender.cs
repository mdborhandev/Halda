namespace Halda.Utilities.SMS
{
    public interface ISMSSender
    {
        Task<bool> SMSSend(string number, string msgbody);
    }
}
