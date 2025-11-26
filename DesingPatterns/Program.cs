// See https://aka.ms/new-console-template for more information

using DesingPatterns.Singleton;

Console.WriteLine("Hello, World!");

//No permite crear un objeto con la palabra new por que esta privado el constructor
var singleton = Singleton.Instance;

//No permite crear un objeto con la palabra new por que esta privado el constructor
var log = Log.Instance;
log.Save("Mensaje de log");
log.Save("Mensaje de log b");

var log2 = Log.Instance;
log.Save("Mensaje de logC");
log.Save("Mensaje de log D");

if (log == log2) Console.WriteLine("Son el mismo objeto");

