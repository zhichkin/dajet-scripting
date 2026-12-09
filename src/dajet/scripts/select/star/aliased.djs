
PRIVATE @Таблица array

USE 'MS_TEST'

  SELECT Документы.*, Остатки.Количество
    INTO @Таблица
    FROM Документ.Приход AS Документы
   INNER JOIN РегистрНакопления.ОстаткиТовара AS Остатки
      ON Документы.Ссылка = Остатки.Регистратор

  PRINT 'ROW COUNT = ' + ROW_COUNT()

END

RETURN @Таблица