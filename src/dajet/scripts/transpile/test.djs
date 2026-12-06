
DECLARE @database string -- use in dynamic scripts

DECLARE @boolean   boolean = TRUE
DECLARE @decimal   decimal = 1.23
DECLARE @integer   integer = 1234
DECLARE @datetime datetime = '2026-08-01 12:34:56'
DECLARE @string     string = 'Это текст'
DECLARE @binary     binary = 0x00000001
DECLARE @uuid         uuid = '11112222-3333-4444-5555-666677778888'
DECLARE @entity     entity = {111:22222222-3333-4444-5555-666677778888}

DECLARE @array array(string) = [ 'a', 'b', 'c' ]

PRIVATE @output_ms array
PRIVATE @output_pg array

USE 'MS_TEST' --@database

  SELECT Ссылка, Код, Наименование
    INTO @output_ms
    FROM Справочник.Номенклатура
   WHERE Код = @boolean
     AND Код = @decimal
     AND Код = @integer
     AND Код = @datetime
     AND Код = @string
     AND Код = @binary
     AND Код = @uuid
     AND Код = @entity
     AND Код = TYPEOF(@entity)
     AND Код = UUIDOF(@entity)
     AND Код = UUIDDB(@uuid)
     AND Код = ROW_COUNT()
     AND Код IN (@array)
END

USE 'PG_TEST' --@database

    SELECT Ссылка, Код, Наименование
      INTO @output_pg
      FROM Справочник.Номенклатура
     WHERE Код = @boolean
       AND Код = @decimal
       AND Код = @integer
       AND Код = @datetime
       AND Код = @string
       AND Код = @binary
       AND Код = @uuid
       AND Код = @entity
       AND Код = TYPEOF(@entity)
       AND Код = UUIDOF(@entity)
       AND Код = UUIDDB(@uuid)
       AND Код = ROW_COUNT()
       AND Код IN (@array)
END

PRINT @output_ms
PRINT @output_pg