public class DoorMachine
{
    // Bikin state yang tersedia
    private enum StatePintu { Terkunci, Terbuka };

    // Set state awal
    private StatePintu currentState = StatePintu.Terkunci;

    public DoorMachine()
    {
        Console.WriteLine("Pintu terkunci");
    }

    // Method untuk transisi state
    public void BukaPintu()
    {
        currentState = StatePintu.Terbuka;
        Console.WriteLine("Pintu tidak terkunci");
    }

    public void KunciPintu()
    {
        currentState = StatePintu.Terkunci;
        Console.WriteLine("Pintu terkunci");
    }
}