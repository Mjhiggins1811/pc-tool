using System.Collections.Generic;

namespace Resources
{
    public class ResourceDictionary
    {

        private Dictionary<string, object> _resources; 

        public Dictionary<string, object> Resources
        {
            get{ return _resources; }
            private set{ _resources = value; }
        }

        public ResourceDictionary()
        {
            _resources = new Dictionary<string, object>();
        }

        public void AddResource<T>(string name, T data)
        {
            Resources.Add(name, data);
        }

        public T GetResource<T>(string name)
        {
            return (T)Resources[name];
        }

    }

    public class ResourceList
    {
        private List<object> _resources;
        public List<object> Resources
        {
            get{ return _resources; }
            private set{ _resources = value; }
        }

        public ResourceList()
        {
            _resources = new List<object>();
        }

        public void AddResource<T>(T data)
        {
            Resources.Add(data);
        }

        public T GetResourceById<T>(int index)
        {
            return (T)Resources[index];
        }

        public void RemoveResourceByIndex(int index)
        {
            Resources.RemoveAt(index);
        }

        public void RemoveResourceByValue<T>(T data)
        {
            Resources.Remove(data);
        }
    }
}
