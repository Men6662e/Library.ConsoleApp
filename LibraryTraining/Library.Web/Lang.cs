using System.Globalization;

namespace Library.Web;

public static class Lang
{
    private static readonly Dictionary<string, Dictionary<string, string>> Texts = new Dictionary<string, Dictionary<string, string>>
    {
        ["SiteTitle"] = new Dictionary<string, string>
        {
            ["ru"] = "Новогодняя Библиотека 2027",
            ["en"] = "New Year Library 2027",
            ["fr"] = "Bibliothèque du Nouvel An 2027"
        },
        ["Subtitle"] = new Dictionary<string, string>
        {
            ["ru"] = "Личный праздничный каталог книг и выдач",
            ["en"] = "Personal festive catalog of books and loans",
            ["fr"] = "Catalogue festif personnel de livres et d'emprunts"
        },
        ["InCollection"] = new Dictionary<string, string>
        {
            ["ru"] = "В коллекции",
            ["en"] = "In collection",
            ["fr"] = "Dans la collection"
        },
        ["FreeSlots"] = new Dictionary<string, string>
        {
            ["ru"] = "Доступно мест",
            ["en"] = "Available slots",
            ["fr"] = "Places disponibles"
        },
        ["TotalCopies"] = new Dictionary<string, string>
        {
            ["ru"] = "Всего экземпляров",
            ["en"] = "Total copies",
            ["fr"] = "Exemplaires au total"
        },
        ["IssuedCopies"] = new Dictionary<string, string>
        {
            ["ru"] = "Выдано читателям",
            ["en"] = "Issued to readers",
            ["fr"] = "Prêtés aux lecteurs"
        },
        ["BookList"] = new Dictionary<string, string>
        {
            ["ru"] = "📚 Список книг",
            ["en"] = "📚 Book List",
            ["fr"] = "📚 Liste des livres"
        },
        ["ArchiveBtn"] = new Dictionary<string, string>
        {
            ["ru"] = "📦 Архив",
            ["en"] = "📦 Archive",
            ["fr"] = "📦 Archives"
        },
        ["ColTitle"] = new Dictionary<string, string>
        {
            ["ru"] = "Название",
            ["en"] = "Title",
            ["fr"] = "Titre"
        },
        ["ColAuthor"] = new Dictionary<string, string>
        {
            ["ru"] = "Автор",
            ["en"] = "Author",
            ["fr"] = "Auteur"
        },
        ["ColAvailable"] = new Dictionary<string, string>
        {
            ["ru"] = "Доступно",
            ["en"] = "Available",
            ["fr"] = "Disponible"
        },
        ["ColActions"] = new Dictionary<string, string>
        {
            ["ru"] = "Действия",
            ["en"] = "Actions",
            ["fr"] = "Actions"
        },
        ["EmptyCatalog"] = new Dictionary<string, string>
        {
            ["ru"] = "Список книг пуст. Добавьте новую книгу под ёлку или проверьте архив!",
            ["en"] = "The book list is empty. Add a new book under the tree or check the archive!",
            ["fr"] = "La liste des livres est vide. Ajoutez un livre sous le sapin ou vérifiez les archives !"
        },
        ["BtnDelete"] = new Dictionary<string, string>
        {
            ["ru"] = "🗑️ Удалить",
            ["en"] = "🗑️ Delete",
            ["fr"] = "🗑️ Supprimer"
        },
        ["AddBookTitle"] = new Dictionary<string, string>
        {
            ["ru"] = "🎁 Добавить книгу",
            ["en"] = "🎁 Add Book",
            ["fr"] = "🎁 Ajouter un livre"
        },
        ["BtnAdd"] = new Dictionary<string, string>
        {
            ["ru"] = "Добавить под ёлку",
            ["en"] = "Put under the tree",
            ["fr"] = "Mettre sous le sapin"
        },
        ["IssueBookTitle"] = new Dictionary<string, string>
        {
            ["ru"] = "❄️ Выдать книгу",
            ["en"] = "❄️ Issue Book",
            ["fr"] = "❄️ Prêter un livre"
        },
        ["SelectBook"] = new Dictionary<string, string>
        {
            ["ru"] = "Выберите книгу...",
            ["en"] = "Select a book...",
            ["fr"] = "Choisissez un livre..."
        },
        ["ReaderPlaceholder"] = new Dictionary<string, string>
        {
            ["ru"] = "Имя читателя",
            ["en"] = "Reader's name",
            ["fr"] = "Nom du lecteur"
        },
        ["BtnIssue"] = new Dictionary<string, string>
        {
            ["ru"] = "Выдать на праздники",
            ["en"] = "Issue for holidays",
            ["fr"] = "Prêter pour les fêtes"
        },
        ["ActiveLoansTitle"] = new Dictionary<string, string>
        {
            ["ru"] = "🕯️ Активные выдачи",
            ["en"] = "🕯️ Active Loans",
            ["fr"] = "🕯️ Emprunts en cours"
        },
        ["NoActiveLoans"] = new Dictionary<string, string>
        {
            ["ru"] = "Все книги вернулись домой к празднику!",
            ["en"] = "All books are back home for the holidays!",
            ["fr"] = "Tous les livres sont rentrés pour les fêtes !"
        },
        ["BtnReturn"] = new Dictionary<string, string>
        {
            ["ru"] = "Вернуть",
            ["en"] = "Return",
            ["fr"] = "Retourner"
        },
        ["ArchiveTitle"] = new Dictionary<string, string>
        {
            ["ru"] = "Архив книг",
            ["en"] = "Book Archive",
            ["fr"] = "Archives des livres"
        },
        ["ArchiveSubtitle"] = new Dictionary<string, string>
        {
            ["ru"] = "Удалённые из основного каталога книги",
            ["en"] = "Books removed from the main catalog",
            ["fr"] = "Livres retirés du catalogue principal"
        },
        ["ArchiveCardTitle"] = new Dictionary<string, string>
        {
            ["ru"] = "📚 Книги в архиве",
            ["en"] = "📚 Books in archive",
            ["fr"] = "📚 Livres archivés"
        },
        ["ArchiveEmpty"] = new Dictionary<string, string>
        {
            ["ru"] = "В архиве пока пусто.",
            ["en"] = "The archive is currently empty.",
            ["fr"] = "Les archives sont actuellement vides."
        },
        ["ConfirmDeleteTitle"] = new Dictionary<string, string>
        {
            ["ru"] = "Подтверждение удаления",
            ["en"] = "Confirm Deletion",
            ["fr"] = "Confirmation de suppression"
        },
        ["ConfirmDeleteText"] = new Dictionary<string, string>
        {
            ["ru"] = "Вы точно хотите безвозвратно удалить книгу",
            ["en"] = "Are you sure you want to permanently delete the book",
            ["fr"] = "Voulez-vous vraiment supprimer définitivement le livre"
        },
        ["BtnCancel"] = new Dictionary<string, string>
        {
            ["ru"] = "Отменить",
            ["en"] = "Cancel",
            ["fr"] = "Annuler"
        },
        ["BtnConfirmDelete"] = new Dictionary<string, string>
        {
            ["ru"] = "Да, удалить",
            ["en"] = "Yes, delete",
            ["fr"] = "Oui, supprimer"
        },
        ["BackToLibrary"] = new Dictionary<string, string>
        {
            ["ru"] = "← Назад в библиотеку",
            ["en"] = "← Back to library",
            ["fr"] = "← Retour à la bibliothèque"
        },
        ["BtnRestore"] = new Dictionary<string, string>
        {
            ["ru"] = "♻️ Восстановить",
            ["en"] = "♻️ Restore",
            ["fr"] = "♻️ Restaurer"
        },
        ["MsgInvalidInput"] = new Dictionary<string, string>
        {
            ["ru"] = "Ошибка: заполните все поля корректно.",
            ["en"] = "Error: please fill in all fields correctly.",
            ["fr"] = "Erreur : veuillez remplir correctement tous les champs."
        },
        ["MsgBookAdded"] = new Dictionary<string, string>
        {
            ["ru"] = "Добавлена книга «{0}».",
            ["en"] = "Book «{0}» has been added.",
            ["fr"] = "Le livre «{0}» a été ajouté."
        },
        ["MsgDuplicateIsbn"] = new Dictionary<string, string>
        {
            ["ru"] = "Ошибка: книга с таким ISBN уже существует.",
            ["en"] = "Error: a book with this ISBN already exists.",
            ["fr"] = "Erreur : un livre avec cet ISBN existe déjà."
        },
        ["MsgBookNotFound"] = new Dictionary<string, string>
        {
            ["ru"] = "Ошибка: книга не найдена.",
            ["en"] = "Error: book not found.",
            ["fr"] = "Erreur : livre introuvable."
        },
        ["MsgCannotArchiveLoaned"] = new Dictionary<string, string>
        {
            ["ru"] = "Ошибка: нельзя переместить книгу «{0}» в архив, пока она на руках у читателей.",
            ["en"] = "Error: cannot move «{0}» to archive while it is borrowed by readers.",
            ["fr"] = "Erreur : impossible d'archiver «{0}» tant qu'il est emprunté."
        },
        ["MsgMovedToArchive"] = new Dictionary<string, string>
        {
            ["ru"] = "Книга «{0}» перемещена в архив.",
            ["en"] = "Book «{0}» moved to archive.",
            ["fr"] = "Le livre «{0}» a été déplacé aux archives."
        },
        ["MsgBookIssued"] = new Dictionary<string, string>
        {
            ["ru"] = "Выдана книга «{0}». Вернуть до {1}.",
            ["en"] = "Issued «{0}». Return by {1}.",
            ["fr"] = "Livre «{0}» prêté. À retourner avant le {1}."
        },
        ["MsgBookReturned"] = new Dictionary<string, string>
        {
            ["ru"] = "Книга возвращена.",
            ["en"] = "Book has been returned.",
            ["fr"] = "Le livre a été retourné."
        },
        ["MsgRestored"] = new Dictionary<string, string>
        {
            ["ru"] = "Книга «{0}» восстановлена в основной каталог.",
            ["en"] = "Book «{0}» restored to the main catalog.",
            ["fr"] = "Le livre «{0}» a été restauré dans le catalogue principal."
        },
        ["MsgCannotDeleteLoaned"] = new Dictionary<string, string>
        {
            ["ru"] = "Нельзя удалить книгу «{0}», пока она находится на руках у читателя.",
            ["en"] = "Cannot delete «{0}» while it is still borrowed by a reader.",
            ["fr"] = "Impossible de supprimer «{0}» tant qu'il est emprunté par un lecteur."
        },
        ["MsgDeletedForever"] = new Dictionary<string, string>
        {
            ["ru"] = "Книга «{0}» удалена навсегда.",
            ["en"] = "Book «{0}» deleted forever.",
            ["fr"] = "Le livre «{0}» a été supprimé définitivement."
        }
    };

    private static readonly Dictionary<string, Dictionary<string, string>> BookData = new Dictionary<string, Dictionary<string, string>>
    {
        ["Война и мир"] = new Dictionary<string, string>
        {
            ["en"] = "War and Peace",
            ["fr"] = "Guerre et Paix"
        },
        ["Преступление и наказание"] = new Dictionary<string, string>
        {
            ["en"] = "Crime and Punishment",
            ["fr"] = "Crime et Châtiment"
        },
        ["Вишнёвый сад"] = new Dictionary<string, string>
        {
            ["en"] = "The Cherry Orchard",
            ["fr"] = "La Cerisaie"
        },
        ["Лев Толстой"] = new Dictionary<string, string>
        {
            ["en"] = "Leo Tolstoy",
            ["fr"] = "Léon Tolstoï"
        },
        ["Фёдор Достоевский"] = new Dictionary<string, string>
        {
            ["en"] = "Fyodor Dostoevsky",
            ["fr"] = "Fiodor Dostoïevski"
        },
        ["Антон Чехов"] = new Dictionary<string, string>
        {
            ["en"] = "Anton Chekhov",
            ["fr"] = "Anton Tchekhov"
        }
    };

    public static string BookText(string original)
    {
        var code = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
        if (BookData.TryGetValue(original, out var dict) && dict.TryGetValue(code, out var translated))
        {
            return translated;
        }
        return original;
    }

    public static string T(string key)
    {
        var code = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
        if (Texts.TryGetValue(key, out var dict))
        {
            if (dict.TryGetValue(code, out var value)) return value;
            if (dict.TryGetValue("ru", out var fallback)) return fallback;
        }
        return key;
    }

    public static string T(string key, params object[] args) => string.Format(T(key), args);
}