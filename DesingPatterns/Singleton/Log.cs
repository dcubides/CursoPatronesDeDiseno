namespace DesingPatterns.Singleton;

public class Log
{
    private static readonly Log _instance =  new Log();
    private string _path = "log.txt";

    public static Log Instance {
        get
        {
            return _instance;
        }
    }

    private Log()
    {
        
    }

    public void Save(string message)
    {
        File.AppendAllText(_path, message + Environment.NewLine);
    }

}

//Modo de uso 

//No permite crear un objeto con la palabra new por que esta privado el constructor
// var log = Log.Instance;
// log.Save("Mensaje de log");
// log.Save("Mensaje de log b");
//
// var log2 = Log.Instance;
// log.Save("Mensaje de logC");
// log.Save("Mensaje de log D");
//
// if (log == log2) Console.WriteLine("Son el mismo objeto");