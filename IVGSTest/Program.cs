using IVGSPlugin;

Console.WriteLine("Starting IVGS Test...");

bool result = IVGS.Initialize();

Console.WriteLine("Initialize: " + result);

if (result)
{
    bool speak = IVGS.Speak(10);

    Console.WriteLine("Speak Result: " + speak);

    Console.ReadLine();

    IVGS.Stop();

    IVGS.Close();
}