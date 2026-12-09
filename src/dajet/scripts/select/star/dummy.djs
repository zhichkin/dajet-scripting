
PRIVATE @Таблица array

USE 'MS_TEST'

  SELECT T.* INTO @Таблица

  PRINT 'ROW COUNT = ' + ROW_COUNT()

END

RETURN @Таблица