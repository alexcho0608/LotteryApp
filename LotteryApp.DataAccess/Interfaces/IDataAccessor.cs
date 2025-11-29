namespace LotteryApp.DataAccess.Interfaces
{
    public interface IDataAccessor<T>
    {
        public T GetConfigData();
    }
}