namespace Tools;

public sealed class Log
{
    private static Log _instance =  null;
    private string _path;
    private static object _lock = new object();

    public static Log GetInstance(string path)
    {
        lock (_lock) //El lock se usa para trabajar con singleton sincronicamente, por ejemplo en caso de que dos hilos quieran crear un objeto
        {
            if (_instance == null)
                _instance = new Log(path);
        }
        
        return _instance;
    }

    private Log(string path)
    { 
        _path = path;
    }

    public void Save(string message)
    {
        File.AppendAllText(_path, message + Environment.NewLine);
    }
}