using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Google.Cloud.Firestore;
using Google.Cloud.Firestore.V1;

namespace api_payment.Data;

public class FirebaseContext
{
    //aqui guarda a conexao com o firestore dentro da classe, mesmo que ta configurado na program

    //firestoreDb = conexao geral com o banco
    //firestoreContext = organizador de colecoes
    private readonly FirestoreDb _db;

    public FirebaseContext(FirestoreDb db)
    {
        _db = db;
    }
    
    // isso cria um atalho para a colecao users, ao inves de escrever toda hora _db.Collection("users"), nós escrevemos apenas _context.Users, assim por diante
    public CollectionReference Users => _db.Collection("users");
    public CollectionReference Orders => _db.Collection("orders");
    public CollectionReference Payments => _db.Collection("payments");
}