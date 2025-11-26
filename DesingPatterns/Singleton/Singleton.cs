namespace DesingPatterns.Singleton;

public class Singleton
{
    //patro para crear objetos, solo puede haber un objeto
    //Solo permite un objeto conectado a el
    //Aseguramos que solo exista un objeto conectado a el 
    
    //este es el unico objeto que crearemos sobre la clase
    private readonly static Singleton _instance = new Singleton();
    
    public  static Singleton Instance => _instance;

    //para esto hacemos un constructor privado
    private Singleton()
    {
        
    }
    
}

//modo de uso 
//No permite crear un objeto con la palabra new por que esta privado el constructor
//var singleton = Singleton.Instance;