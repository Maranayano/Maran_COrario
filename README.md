# Maran Ayano 3AII
# Progetto Classe COrario

## Descrizione del progetto
Il progetto consiste in una classe C#, progettata per gestire orari. La classe permette di eseguire calcoli tra orari, confronti tra orari e operazioni di normalizzazione.

## Funzionalità implementate

### Costruttori
- **Default:** Inizializza l'orario a 00:00:00.
- **Da secondi totali:** Converte un intero rappresentante il totale dei secondi nell'orario completo.
- **Dati tutti i valori:** Riceve i tre valori separati e li normalizza.

### Property
- **secondi, minuti, ore:** Metodi assegnazione dei valori con normalizzazione (0-59 per minuti esecondi, 0-23 per le ore).

### Operatori sovraccaricati
- **Aritmetici:** + , - , * .
- **Confronto:** `== e !=.
- **Paragone:** >> e <<.

### Metodi di istanza
- Normalizza(): Controlla e mantiene i valori in modo che siano reali .
- ToString(): Restituisce l'orario in formato stringa.
- ToSecondi(): Calcola il totale dei secondi dell'orario.
- Aggiungi(int sec): Somma un numero di secondi all'orario.
- Aggiungi(int o, int m, int s): Somma ore, minuti e secondi specifici all'orario.

### Metodi Statici
- Confronta(orario1, orario2): Confronta e restituisce il maggiore.

## Esempio di utilizzo

// Creazione di un orario
COrario oraInizio = new COrario(45, 30, 10); // 10:30:45
COrario durata = new COrario(3600);           // 01:00:00

// Operazione di somma
COrario oraFine = oraInizio + durata;

// Output dei risultati
Console.WriteLine("Inizio: " + oraInizio.ToString());
Console.WriteLine("Fine: " + oraFine.ToString());

// Confronto
if (oraFine >> oraInizio) {
    Console.WriteLine("L'orario finale è successivo a quello iniziale.");
}
