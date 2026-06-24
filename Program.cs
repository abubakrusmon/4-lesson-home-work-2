using models;

Photobook a = new Photobook();
Console.WriteLine($"Альбом по умолчанию: {a.Getnumberpages()} страниц");

Photobook b = new Photobook(24);
Console.WriteLine($"Альбом на заказ: {b.Getnumberpages()} страниц");

Bigphotobook c = new Bigphotobook();
Console.WriteLine($"Большой альбом: {c.Getnumberpages()} страниц");