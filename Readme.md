# Rekrutacja InsERT - zadanie rekrutacyjne

### Treść zadania:

Napisać aplikację, która:

- Pobiera cyklicznie kursy walut z tabeli B udostępnionej przez NBP i zapisuje je
- Pozwala tworzyć i nazywać "portfele wielowalutowe". Portfele mogą być listowane razem z swoją zawartością.
- Pozwala wykonywać następujące transakcje:
- Zasilenie portfela dowolną kwotą w dowolnej walucie dostępnej w tabeli B
- Wypłatą z portfela dowolnej kwoty dostępnej w portfelu
- Konwersję części zawartości portfela na inną walutę, z wykorzystaniem najnowszych dostępnych kursów (przeliczenie musi odbyć się za pośrednictwem waluty PLN oczywiście)
- Aplikacja nie musi posiadać interfejsu, a jedynie samo API udostepniające w/w możliwości. Bez autoryzacji i autentykacji.

### Pytana do odpowiedzi poza aplikacją (moje odpowiedzi znajdują się w tym dokumencie na końcu)
- W jaki sposób (z użyciem jakich usług) aplikacja mogłaby być wdrożona w platformę Azure
- W jaki sposób zapewnić wydajne działanie aplikacji jeśli transakcji wykonywanych będzie bardzo dużo
- Transakcje muszą być raportowane do systemów zewnętrznych - transakcja w "naszym" systemie nie jest "zatwierdzona" póki system zewnętrzny jej nie zaakceptuje. Jak można by przerobić aplikację by to zapewnić.

## Komenatrz

Pisząc tę aplikację chciałem zaprezentować swoje podejście do budowy projektu i pisania kodu. **Chcę zaznaczyć, mam świaodmość, że to nieduży program i nie chciałbym zostać posądzony o overengineering** jak na taką wielkość aplikacji, bo oczywiście da się ją zamknąć w jednym projekcie. Uznałem, że nawet na tyle prosta aplikacja może być polem do zaprezentowania się.
Aplikacja jest przygotowana pod łatwe uruchomienie lokalne, w środowisku developerskim lub co najwyżej testowym i nie powinna w taki sposób być deployowana na produkcję, o czym w paru miejscach wspominam niżej.

---

## Spis treści

* [Uruchomienie](#uruchomienie)
* [Konteneryzacja](#konteneryzacja)
* [Architektura i struktura projektu](#architektura)
* [Technologie](#technologie)
* [Odpowiedzi na pytania rekrutacyjne](#odpowiedzi)

---

## Uruchomienie

Aplikacja jest uruchamiana w kontenerze Docker. Opróćz samego doku dołączyłem kontener z bazą danych PostgreSQL oraz pgAdmin jesli chcielibyście zajrzeć łatwo do bazy (ale można tam się podpiąć dowolbym DB mangerem - dostępy niżej). Aby uruchamić aplikację na komputerze musi być zainstalowany Docker.

Uruchomienie odbywa się poprzez wywołanie poniższego polecenia z katalogu solucji:
```bash
docker compose -f docker-compose.yml up -d
```

W poleceniu wskazany jest explicit plik docker-compose.yml, ponieważ znajduje się też jego override, którego w takim przypadku uruchamiać nie chcemy, a jest on potrzebny do uruchamiania tego z poziomu VisualSatuo.

## Konteneryzacja

Po tym jak zostaną stworzone obrazy i zbudowane kontenery:

- powstanie server bazy danych: Postgres, dostępny na ```localhost:5432``` (lub ```postgres``` w sieci dockera). User: ```dbuser```, Password: ```dbpassword```
- powstanie db manager (pgAdmin), dostępny na ```http://localhost:8083``` User: ```admin@example.com``` Password: ```admin```
- postanie volumen z bazą danych
- aplikacją uruchomi migracje schematu bazy danych (Dockerfile jako entrypoint ma plik ```entrypoint.sh``` w którym jest to napisane) tworząc wymagane tabele, klucze i indeksy
- uruchomione zostanie API dostępne pod ```http://localhost:8080```
- dokumentacja API wraz z możliwością testowania pod ```http://localhost:8080/swagger/index.html```


Nieprodukcyjne podejście: 

>Docelowo oczywiście baza danych nie powinna iść z kontenerem aplikacji. Dodatkowo w pliku ```docker-compose.yml``` oraz ```appsettings.json``` sa wpisane secrety i dostępy, co też powinno być zrealizowane poprzez zmienne środowiskowe w pliku ```.env``` lub jakiś vault. Natomiast plik ten nie jest umieszczany w repozytorium (.gitignore) a mi zależało na szybkim uruchomieniu, bez konieczności przekazywania dostępów innym kanałem. No i oczywiście w rzeczywistej dokumentacji nie umieszczałbym dostępów w pliku Readme.MD :)


---

## Architektura

Aplikacja powstała w architekturze Onion Clean Architecture z układem warstw jak poniżej:

![Image](onion.png "png")

Zgodnie zasadą każda z warstw zewnętrznych ma dostep tlyko do warstw niższych.

### Struktura projektu:

- **Insert.CurrencyWallet.Domain** - reprezentuje najgłębszą warstwę. Nie posiwda żadnych zależności do warstw wyższych, ani bibliotek. Zawiera implementację obiuektów domentowych według podejśącia DDD. Aktualnie są 3 encje:
    - ```Wallet``` - reprezentuje portfel, to nasz AggregateRoot. Realizuje logike biznesową (zaislenie, wypłata, konwersja)
    - ```WalletBalance``` - salda portfela w konkretnych walutach
    - ```ExchangeRates``` - kursy walut. To jest kolejny AggregateRoot. Tu z kolei zastosowałem inne podejście - kolekcja poszczególnych walut jest zagregowana w obiekt JSON a nie tabelę podrzędną.
W tej warstwie dostarczone są też abstrakcje repozytoriów, oczywiście bez implemetacji, aby nie wiązać tej warstwy ze sposobem przechowywania danych.  Znajduje się tu również mapa walut, które zaokrąglane są inaczej niż 2 miejsca po przecinku, co jest wykorzystywane do odpowiedniego zapisywania kwot oraz walidacji.
- **Insert.CurrencyWallet.Application** - bardziej zewnętrzna warstwa. Zawiera obługę logiki aplikacyjnej w modelu CQRS realizowanym za pomocą Mediatora (MediatR). 
    - W bieżącej implementacji modele zapisu i odczytu przechowywane są w tym smaym miejscu (ale warstwa ta o tym nie wie). Jest to punkt wyjściowy do dalszej rozbudowy CQRS. Dodatkowo mamy jasny podział na odseparowane handlery realizujące poszczególne przypadki biznesowe
    - Znajdują się tu również reguły walidacyjne oraz pipielne mediatora
    - Serwisy aplikacyjne - ```IExchangeRateService``` który realizuje dostęp i aktualizację kursów walut. Ponieważ jak wspomniałem wcześniej kursy walut zagregaowałem razem, nie byłoby optymalne sięgać po te dane za każdym razem. Ponieważ z kolei kursy wlaut aktualizowane są raz na dobę, to po ich pobraniu trafiają one do lokalnego cache, dzięki czemu dostęp do nich jest natychmiastowy, a invalidacja "cache" następuje po aktualizacji kursów. Uwaga: ponieważ aktualnie "cache" to po prostu kolekcja w pamięci (a serwis jest zarejestrowany w DI jako singleton) to oprócz interfejsu jest tu jego implementacja. Gdyby natomiast cache był realizowany inaczej, np: w Redisie, to wtedy powstałaby zależność zewnętrzna i implementacja powinna znaleźć się w warstwie Infrastructure, a tutaj pzostać jedynie abastrakcja, analogicznie jak ma to teraz miejsce z klientem do API BNP.
- **Insert.CurrencyWallet** - Odpowiada za zewnętrzną warstwę. Zawiera implementacje kontrolerów, przygotowanych pod wersjonowanie, start hosta, podmianę standardowego DI na Autofac, oraz obiekty DTO requestów.
- **Insert.CurrencyWallet.Infrastuture** - druga zewnętrzna warstwa zaierajace techniczne szczegoły implementacji;
    - dostęp do danych: implementacje repozytoriów, Unit Of Work, konfiguiracja mapowania ORM - tu uzyty EFCore.
    - implementacja zewnętrznego API clienta NBP wraz z HostedService, który cyklicznie raz na dobę (za wyjątkiem pierwszego pobrania) pobiera waluty (godzina pobierania jest w pliku appsettings.json). HttpCliuent jest skonfigurowany do trzykrotnego ponawiania pobrania kursów walut w przypadku wystąpienia HttpRequestException albo zwróćenia kodu 5XX/408.
    - settingsy
    - agrgacja modułów DI

Pozostałe projekty:
- **Insert.CurrencyWallet.Infrastuture** - przechowuje i uruchamia migracje na bazie danych. Nie jest uruchamiany przy starcie aplikacji, a tlyko gdy schemat bazy wymaga aktualizacji
- **Insert.CurrencyWallet.Domain.Tests** - unit testy logiki domenowej
- **Insert.CurrencyWallet.Application.Tests** - przykład testów handlerów, ale dostęp do bazy jest zamockowany, nie jest to pełny test integracyjny, który mogłby powstać np. przy uzyciu testConatiners i byc uruchamiany w pipeline.

---

## Technologie

W projekcie użyłem następujących bibliotek i podejść:
-  ```EFCore``` ORM, wraz z ```EFCoreMigration```
- ```Autofac``` - kontener DI o znacznie większych możliwościach niż standardowy wbudowany w .NET
- ```MediatR``` - używam do oddzielenia implementacji logiki od sieebie na poszczegolne handlery (Separation of Concerns) i stanowi dobrą bazę do implementacji CQRS. Łatwo umozliwia też wpięcie w pipeline dodatkowych działać (ja wykorzystałam w ten sposób validację)
- ```FluentValidator``` - biblioteka do budowania czytelnych walidatorów w oddzieleniu od modelu.
- ```xUnit``` - używam do testów
- ```Moq``` - używam do mockowania zależności w testach
- ```FluentAssertions``` - prostya biblioteka do tworzenia czytalnych assercji w testach.

---

## Odpowiedzi

### W jaki sposób (z użyciem jakich usług) aplikacja mogłaby być wdrożona w platformę Azure

W najprostszej postaci wdrożyłbym to na Azure AppService, np w kilku instancjach. Wtedy zrezgnowałbym z Dockera i w CI/CD (AzureDevOps) z kolei deployował kod .NET. Migracje należałoby wtedy umieścić jako step w pipeline CI/CD przed deploymentem a nie jak ma to miejsce aktualnie przy stacie kontenera. W zależności od zakładanego obciążenia (i szacowanych kosztów) mozna roważyć deployment jako serverless (Azure Functions, odpowiednik AWS lambda). Jeśli aplikacja miałaby być docelowo większym systemem, to zostawiłbym Dockera i użył usługi Kubernetesa: AKS.

 Baza danych może byc hostowana na Azure Database (odpowiednik AWS RDS). Całość (apliakcja + baza) może być skonfigurowana na IaaC i uruchamiana w innym pipeline CI/CD, np. przy stanwianiu nowego środowiska.
 

### W jaki sposób zapewnić wydajne działanie aplikacji jeśli transakcji wykonywanych będzie bardzo dużo

Możemy podejść do tego na dwóch ścieżka. Bez modyfikacji kodu, manipulujac deploymentem oraz modifykując nieco architekturę aplikacji.

Jeśli chodzi o infrastrukturę:
- tak jak wpsomniałem możemy zwiększać liczbę instancji zarówno aplikacji (czy to w AzureApp Service czy na kubernetesie) jak i baz danych. 
- możemy skalować zasoby w górę (pamieć i CPU)
- możemy właczyć autosclaing w zależności od obciązenia
- możemy hostować aplikację jak serverless, co umożliwiwi w peekach obciązenia uruchomienie bardzo wielu instancji 

Jesli rozważamy też przebudowę aplikacji, albo projektujać ją od razu na spodziewane duże obciążenie to:
-  pełny CQRS: zapis odkładać do eventore'a, następnie wysłać event aplikacyjny i agregacje do modelu odcyztowego przeprowdzać niezależnie np. w innym serwisie. W zależności czy spodziewmay się większej ilości  odczytów czy zpaisó, możemy skalować niezależnie od siebie serwisy odczytowe lub zpaisowe, a także klastry baz danych.
- caching. Aktualnie przedstaiłem prosty cache w pamięci, w dodatku niewpsołdzielony per instance, ale można to wydzielić do Redisa. Nie tylko kursy walut ale też najczęsciej pobierane portfele. 
    - można wtedy też wprowadzić API gateway, który przejmie na siebie sprawdzenie czy żądany zasób jeest w cache i nie wywoływać wtedy niepotrzebnie  np. Azure Functions
- redukcja liczby transakcji: apliakcja jest już na to gotowa, ponieważ wprowadza wzorzec UnitOfWork i wiele operacji na bazie danych mozna zebrać w paczkę przed zapisem do bazy.


### Transakcje muszą być raportowane do systemów zewnętrznych - transakcja w "naszym" systemie nie jest "zatwierdzona" póki system zewnętrzny jej nie zaakceptuje. Jak można by przerobić aplikację by to zapewnić.

Aktualnie aplikacja przechowuje saldo środków w danej wlaucie w portfelu. Aby moc zatwierdzać poszczególne transakcje atomowe, należy dodac jeszcze jedną encję (WalletTransactions) z odpowiednim statusem (Pending/Confirmed). Wtedy handlery w swojej logice nie dokonywałyby modyfikacji salda, tlyko zapisywały nową transakcję ze statusem Pending i wysyłały event na jakiś message bus (RabbitMQ, Azure Service Bus, AWS SNS) do którego wpięty byłby ten zewnętrzny system. Gdy ten potwierdziłby transakcje też wysyłaby event konsumowany przez naszą aplikację, która odnajdowałaby zatwierdzoną transakcję i dokonywała aktualizacji salda i zmianiała jej status. Należy przy tym zadbać o odpowiednią kolejnosć przetwrzania eventów po otrzymaniu potwierdzenia. Jeśli działamy asynchroinicznie to nie powinniśmy konsumować eventu, jeśli transakcja wcześniejsza nie została jeszcze zatwierdzona.