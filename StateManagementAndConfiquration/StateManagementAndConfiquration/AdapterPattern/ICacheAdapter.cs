namespace StateManagementAndConfiquration.AdapterPattern
{
    public interface ICacheAdapter
    {
        public T? Get<T>(string key);
        public void Set<T>(string key,T value, TimeSpan expire);
        public bool IsExist(string key);
    }
}
