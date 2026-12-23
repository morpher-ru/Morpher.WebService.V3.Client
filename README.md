# .NET-клиент веб-сервиса ws3.morpher.ru

[![Build status](https://ci.appveyor.com/api/projects/status/3h0xsyon7x2tkh7c/branch/master?svg=true)](https://ci.appveyor.com/project/morpher/morpher-webservice-v3-client/branch/master)

## Установка

Чтобы начать пользоваться веб-сервисом, установите Nuget-пакет [Morpher.WebService.V3.Client](https://www.nuget.org/packages/Morpher.WebService.V3.Client/).

## Склонение на польском языке

```csharp
var morpherClient = new MorpherClient();
var result = morpherClient.Polish.Parse("Maria Skłodowska");
Console.WriteLine(result.Genitive);
Console.WriteLine(result.Gender); // Feminine
Console.WriteLine(result.Number); // Singular
```

`Gender` и `Number` возвращаются только на платных тарифах.

## Числа прописью на польском языке

```csharp
var morpherClient = new MorpherClient();
var result = morpherClient.Polish.Spell(5, "książka");
Console.WriteLine(result.NumberDeclension.Genitive); // pięciu
Console.WriteLine(result.UnitDeclension.Genitive);   // książek
```

## Примеры вызова веб-сервиса

Примеры находятся в файле Morpher.WebService.V3.Client.Samples/[Program.cs](https://github.com/morpher-ru/Morpher.WebService.V3.Client/blob/master/Morpher.WebService.V3.Client.Samples/Program.cs).

