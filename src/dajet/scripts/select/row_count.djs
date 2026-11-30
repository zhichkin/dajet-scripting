
DECLARE @Код string = 'ФР-00000001'

PRIVATE @count integer
PRIVATE @Таблица array

USE 'PG_UNF'

  SELECT Ссылка, Код, Наименование, ЭтоЭлемент
    INTO @Таблица
    FROM Справочник.Номенклатура
   WHERE Код = @Код

  SET @count = ROW_COUNT()

END

PRINT 'ROW_COUNT = ' + @count

IF @count = 0
  THEN RETURN 'Нет данных'
  ELSE RETURN @Таблица
END