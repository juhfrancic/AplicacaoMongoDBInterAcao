// See https://aka.ms/new-console-template for more information
using MongoDB.Driver;

var client = new MongoClient("mongodb://localhost:27017");

var database = client.GetDatabase("InterAcaoMongoDb");  //use nomedobanco

var collection = database.GetCollection<User>("Usuarios"); //use nomeDaColecao

/*var usuario = new User("Felipe", "123@mudar");
collection.InsertOne(usuario);*/

/*var usuarios = collection.Find(_ => true).ToList();

var usuariosNovos = await collection.FindAsync(X => X.IsActive == true).Result.ToListAsync();*/

foreach (var user in await collection.FindAsync(X => X.IsActive == true).Result.ToListAsync())
{
    Console.WriteLine(user);
    Console.WriteLine("---------------");
}

/*var usuariosNovos = new List<User>();
for (int i = 0; i < 1000; i++) {
    usuariosNovos.Add(new User("Maria", "321@mudar"));
    usuariosNovos.Add(new User("João", "456@mudar"));
    usuariosNovos.Add(new User("Ana", "678@mudar")); 
}
collection.InsertMany(usuariosNovos);*/


//var usuario = collection.Find(X => X.Id == "69172b985563c50a4815b9d2").FirstOrDefault();  //Apenas o primeiro com esse nome ou nao encontrado(Default)
//var usuario = collection.Find(X => X.Password == "123@Mudar").ToList();  //Imprimitodos com esse nome 
//Console.WriteLine(usuario.Count);  //Mostra quantos tem essa senha

//Console.WriteLine("Chegou o banco assim:\n" + usuario);
//usuario.Password = "456@mudar";  //Troca em memoria

//collection.ReplaceOne(X => X.Id == usuario.Id, usuario); //Atualiza o usuario com esse id, ele atualiza pimeiro na aplicação e depois replace no mongo
//Console.WriteLine("-----------Alterado------------\n" + collection.Find(X => X.Id == "69172b985563c50a4815b9d2").FirstOrDefault());


/*var usuario = collection.Find(X => X.Id == "69173988e749d0fa10c32299").FirstOrDefault();
usuario.Login = "Ana Livia";
collection.ReplaceOne(X => X.Id == usuario.Id, usuario);
Console.WriteLine("-----------Alterado------------\n" + collection.Find(X => X.Id == "69173988e749d0fa10c32299").FirstOrDefault());

usuario = collection.Find(X => X.Id == "69173988e749d0fa10c32297").FirstOrDefault();
usuario.IsActive = false; 
collection.ReplaceOne(X => X.Id == usuario.Id, usuario);
Console.WriteLine("-----------Alterado------------\n" + collection.Find(X => X.Id == "69173988e749d0fa10c32297").FirstOrDefault());

var filtro = Builders<User>.Filter.Eq(X => X.Id, "69173988e749d0fa10c32297");
collection.UpdateOne(
    filtro,
    Builders<User>.Update.Set(X => X.Login, "Maria Angela")
);
Console.WriteLine("-----------Alterado------------\n" + collection.Find(X => X.Id == "69173988e749d0fa10c32297").FirstOrDefault());

collection.UpdateOne(
    X => X.Id == "69173988e749d0fa10c32299",
    Builders<User>.Update.Set(X => X.Password, "hello@mudar")
);
Console.WriteLine("-----------Alterado------------\n" + collection.Find(X => X.Id == "69173988e749d0fa10c32299").FirstOrDefault());

collection.DeleteOne(X => X.Id == "69172b985563c50a4815b9d2");*/
