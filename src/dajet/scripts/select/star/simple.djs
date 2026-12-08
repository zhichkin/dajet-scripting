
PRIVATE @Таблица array
PRIVATE @Результат integer
PRIVATE @top integer

SET @top = 5

USE 'MS_TEST'

  SELECT TOP 3 *
       --, Товары.*, COUNT(*)
       --, Ссылка, Код, Наименование, ЭтоЭлемент
    INTO @Таблица --INTO @Результат
    FROM Справочник.Номенклатура --AS Товары
   ORDER BY Код --DESC

  PRINT 'ROW COUNT = ' + ROW_COUNT()

END

RETURN @Таблица
--RETURN @Результат