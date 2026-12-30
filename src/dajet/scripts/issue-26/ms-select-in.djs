
PRIVATE @Таблица array
DECLARE @Массив  array(string) = ['MS-001','MS-002','MS-003']
PRIVATE @Элемент string = 'MS-003'

USE 'MS_TEST'
  SELECT Тест = '[MS] Сравнение IN', Наименование
    INTO @Таблица
    FROM Справочник.Номенклатура
   WHERE Код IN (@Массив)
     AND Код IN ('MS-001','MS-002', @Элемент)
END

RETURN @Таблица