namespace SP2026.Business.Models;


public class RefreshHashTokenModel
{
    public Guid Id { get; set; }
    public string HashToken { get; set; } 
    public DateTime Expires { get; set; }
    public DateTime Created { get; set; }
    public Guid IdUser { get; set; }
}
