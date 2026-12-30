
PRIVATE @Таблица array
PRIVATE @uuid    uuid   =      'b188019a-2c11-178f-11f2-044b530ac21c'
PRIVATE @Ссылка  entity = {9579:b188019a-2c11-178f-11f2-044b530ac21c}

USE 'PG_TEST'
  SELECT Тест = '[PG UUIDDB function]', *
       , Формат1С = UUID1C(Регистратор) -- [UUIDDB] Parameter value must be of type 'uuid', 'entity', 'binary(16)' or string literal.
       , ФорматБД = UUIDDB('530ac21c-044b-11f2-9a01-88b1112c8f17') -- NO ERROR =) -- UUIDDB(Регистратор)
    INTO @Таблица
    FROM РегистрНакопления.Остатки
   WHERE Регистратор = UUIDDB('530ac21c-044b-11f2-9a01-88b1112c8f17') --{9579:b188019a-2c11-178f-11f2-044b530ac21c} -- @uuid --'b188019a-2c11-178f-11f2-044b530ac21c' -- UUIDDB('530ac21c-044b-11f2-9a01-88b1112c8f17')
END

RETURN @Таблица