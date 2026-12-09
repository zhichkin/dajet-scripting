
PRIVATE @Таблица array

USE 'MS_TEST'

  SELECT НомерДокумента = Приход.Номер, Остатки.*
    INTO @Таблица
    FROM Документ.Приход AS Приход
   INNER JOIN РегистрНакопления.ОстаткиТовара AS Остатки
      ON Приход.Ссылка = Остатки.Регистратор
   WHERE Приход.Номер = '000001'

  PRINT 'ROW COUNT = ' + ROW_COUNT()

END

RETURN @Таблица