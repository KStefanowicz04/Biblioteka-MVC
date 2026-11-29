Setup programu:
Repozytorium nie zawiera pliku bazy danych. W Visual Studio utwórz bazę lokalną:
1. W Solution Explorer kliknij prawym przyciskiem projekt Biblioteka-MVC.
2. Wybierz Add -> New Folder i nazwij folder AppData, jeśli jeszcze nie istnieje.
3. Kliknij prawym przyciskiem folder AppData, wybierz Add -> New Item... -> SQL Server Database.
4. Nazwij bazę LibraryDatabase.mdf.
5. Otwórz Tools -> NuGet Package Manager -> Package Manager Console i ustaw Default project na Biblioteka-MVC.
6. Uruchom polecenie Update-Database.

Migracje utworzą tabele zgodne z modelami aplikacji. Lokalny plik bazy LibraryDatabase.mdf oraz plik dziennika pozostają poza repozytorium.