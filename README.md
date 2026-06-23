# Maquina-Cafe
# ☕ Máquina de Café — TDD en C#

## ¿Qué es TDD?

**Test Driven Development (Desarrollo Guiado por Pruebas)** es una técnica de desarrollo de software en la que las pruebas se escriben **antes** que el código de producción. El objetivo no es solo probar el software, sino diseñarlo a través de los tests.

### El ciclo TDD: RED → GREEN → REFACTOR

```
        ┌──────────┐
        │   RED    │  ← Escribe un test que FALLA (el código aún no existe)
        └────┬─────┘
             │
        ┌────▼─────┐
        │  GREEN   │  ← Escribe el MÍNIMO código para que el test pase
        └────┬─────┘
             │
        ┌────▼─────┐
        │ REFACTOR │  ← Mejora el código sin romper los tests
        └────┬─────┘
             │
             └──────── (repetir con el siguiente test)
```

| Fase | Descripción |
|------|-------------|
| **RED** | El test falla porque la funcionalidad todavía no existe. Es el punto de partida — define el comportamiento esperado. |
| **GREEN** | Se escribe el código mínimo necesario para que el test pase. No importa si es "feo", solo debe funcionar. |
| **REFACTOR** | Se mejora el código (nombres, estructura, eliminación de duplicaciones) sin modificar el comportamiento. Los tests siguen en verde. |

---

## Historia de Usuario

> **Como** consumidor de café,  
> **deseo** tomar un vaso de café,  
> **para** mitigar el sueño.

### Criterios de Aceptación

- Podré seleccionar entre 3 tamaños de vaso (Pequeño, Mediano, Grande).
- Podré seleccionar la cantidad de azúcar.
- Se mostrará un mensaje si no hay vasos, azúcar o café disponibles.

---

## Casos de Prueba (TC-01 al TC-08)

| # | Test | Clase | Resultado esperado |
|---|------|-------|--------------------|
| TC-01 | `deberiaDevolverUnVasoPequeno` | `TestMaquinaDeCafe` | Retorna el vaso pequeño |
| TC-02 | `deberiaDevolverUnVasoMediano` | `TestMaquinaDeCafe` | Retorna el vaso mediano |
| TC-03 | `deberiaDevolverUnVasoGrande` | `TestMaquinaDeCafe` | Retorna el vaso grande |
| TC-04 | `deberiaDevolverNoHayVasos` | `TestMaquinaDeCafe` | `"No hay Vasos"` |
| TC-05 | `deberiaDevolverNoHayCafe` | `TestMaquinaDeCafe` | `"No hay Cafe"` |
| TC-06 | `deberiaDevolverNoHayAzucar` | `TestMaquinaDeCafe` | `"No hay Azucar"` |
| TC-07 | `deberiaDevolverFelicitaciones` | `TestMaquinaDeCafe` | `"Felicitaciones"` |
| TC-08 | `deberiaRestarCafe` / `deberiaRestarVaso` / `deberiaRestarAzucar` | `TestMaquinaDeCafe` | Descuenta insumos correctamente |

---

## Estructura del Proyecto

```
MaquinaCafe/
├── Class_Maquina_Cafe/
│   ├── Domain/
│   │   ├── Maquina_de_Cafe.cs   ← Lógica principal
│   │   ├── Vaso.cs
│   │   ├── Cafetera.cs
│   │   └── Azucarero.cs
│   ├── Program.cs               ← Consola interactiva
│   └── Class_Maquina_Cafe.csproj
├── Class_Maquina_Cafe.Tests/
│   ├── MaquinaCafeTests.cs      ← Todos los tests TDD
│   └── Class_Maquina_Cafe.Tests.csproj
└── README.md
```

---

## Cómo ejecutar el proyecto

### Requisitos
- [.NET 8 SDK](https://dotnet.microsoft.com/download)

### Ejecutar la aplicación de consola

```bash
cd Class_Maquina_Cafe
dotnet run
```

### Ejecutar los tests

```bash
cd Class_Maquina_Cafe.Tests
dotnet test
```

### Ver resultados detallados de los tests

```bash
dotnet test --logger "console;verbosity=detailed"
```

También puedes abrir el proyecto en **Visual Studio** y usar el **Test Explorer** (Ctrl+E, T) para visualizar los tests en verde.

---

## Ciclo TDD aplicado en este proyecto

### 🔴 Fase RED — Tests primero

Se escribieron los 8 tests de `TestMaquinaDeCafe` **antes** de implementar la clase `Maquina_de_Cafe`. En este punto todos fallaban con error de compilación o `NullReferenceException` porque la lógica no existía.

```csharp
// Ejemplo: test escrito primero, sin implementación
[Fact]
public void deberiaDevolverFelicitaciones()
{
    Vaso vaso = maquinaDeCafe.getTipoDeVaso("pequeno")!;
    string resultado = maquinaDeCafe.getVasoDeCafe(vaso, 1, 3);
    Assert.Equal("Felicitaciones", resultado); // ❌ FALLA
}
```

### 🟢 Fase GREEN — Mínimo código para pasar

Se implementó `getVasoDeCafe` con la lógica mínima: verificar insumos, descontar y retornar `"Felicitaciones"`. Todos los tests pasaron.

```csharp
public string getVasoDeCafe(Vaso vaso, int cantidadDeVasos, int cantidadDeAzucar)
{
    if (vaso.getCantidadVasos() < cantidadDeVasos) return "No hay Vasos";
    if (!_cafetera!.hasCafe(vaso.getContenido()))  return "No hay Cafe";
    if (!_azucarero!.hasAzucar(cantidadDeAzucar))  return "No hay Azucar";
    vaso.giveVasos(cantidadDeVasos);
    _cafetera.giveCafe(vaso.getContenido());
    _azucarero.giveAzucar(cantidadDeAzucar);
    return "Felicitaciones"; // ✅ PASA
}
```

### 🔵 Fase REFACTOR — Código limpio

- Campos de `Maquina_de_Cafe` pasaron de `public` a `private` con prefijo `_`.
- Se agregaron getters para cada campo (`getCafetera()`, `getVasosPequeno()`, etc.).
- Se eliminó el constructor con parámetros a favor del patrón setter para seguir el diseño del diagrama de clases.
- `getTipoDeVaso` refactorizado con expresión `switch`.

---

## Checklist de entrega

- [x] **Tests escritos primero (RED)** — Los 8 tests de `TestMaquinaDeCafe` se escribieron antes de implementar `Maquina_de_Cafe`.
- [x] **Todos los tests en verde (GREEN)** — TC-01 al TC-08 pasan en el Test Explorer (10/10 runs, 0 errores, 0 fallos).
- [x] **Refactor aplicado** — Campos privados, getters, switch expression, sin duplicación.
- [x] **Cobertura completa** — `getTipoDeVaso` y `getVasoDeCafe` cubiertos; casos feliz y de error probados.
- [x] **Commits separados** — Commits diferenciados por fase: `[RED]`, `[GREEN]`, `[REFACTOR]`.
- [x] **README actualizado** — Este documento explica TDD, el ciclo aplicado y cómo ejecutar el proyecto.

---
