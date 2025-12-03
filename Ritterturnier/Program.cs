namespace Ritterturnier
{
    public class Program
    {
        static void Main(string[] args)
        {
            Teilnehmerliste Ritterturnier = new Teilnehmerliste();

            Ritter Tobias = new Ritter("Tobias Maximilian Hirzenberger", "06601254825", "der Behinderte");
            Ritter Eric = new Ritter("Eric König", "06608273645", "der fliegende Deutschländer");
            
            Knappe Raj = new Knappe("Raj Krishan", "06602755288", 8);
            Knappe Leon = new Knappe("Leon Rafael Pichler", "06508639256", 10);

            Keule Anaconda = new Keule("Anaconda");
            Schwert Bonesplitter = new Schwert("Bonesplitter");

            Tobias.addKnappe(Leon);
            Tobias.addWaffe(Bonesplitter);

            Eric.addKnappe(Raj);
            Eric.addWaffe(Anaconda);

            Ritterturnier.addTeilnehmer(Tobias);
            Ritterturnier.addTeilnehmer(Eric);

            Console.WriteLine(Ritterturnier.listeAlleTeilnehmer());
        }
    }
}