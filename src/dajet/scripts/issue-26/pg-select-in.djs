
PRIVATE @Таблица array
DECLARE @Массив  array(string) = ['PG-001','PG-002','PG-003']
PRIVATE @Элемент string = 'PG-003'

USE 'PG_TEST'
  SELECT Тест = '[PG] Сравнение IN', Наименование
    INTO @Таблица
    FROM Справочник.Номенклатура
   WHERE Код IN (@Массив)
     AND Код IN ('PG-001','PG-002', @Элемент)
END

RETURN @Таблица