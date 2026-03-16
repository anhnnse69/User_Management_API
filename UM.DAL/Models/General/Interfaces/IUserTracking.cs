namespace UM.DAL.Models.General.Interfaces
{
    public interface IUserTracking
    {
        string CreateBy { get; set; }
        string LastModifiedBy { get; set; }
    }
}
