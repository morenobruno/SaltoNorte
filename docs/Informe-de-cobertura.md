# SaltoNorte · Informe de pruebas y cobertura

Ejecución PromocionesYConcurrencia. Casos ejecutados: 16. Aprobados: 16.

| Ensamblado | Líneas ejecutadas / medibles |
|---|---:|
| SaltoNorte.Application | 53/487 (10,88 %) |
| SaltoNorte.Domain | 403/798 (50,50 %) |
| SaltoNorte.Infrastructure | 831/1018 (81,63 %) |
| Total medido | 1287/2303 (55,88 %) |

Sin la carpeta Migrations: 584/1586 (36,82 %). WebApi no aparece en los XML de cobertura. Las líneas se combinaron por ensamblado, archivo y número de línea.

## Casos ejecutados

- SaltoNorte.Application.Tests.CasosDeUsoReservaTests.Cancelar_CuandoEsElTitular_GuardaYPublicaLaCancelacion — Passed
- SaltoNorte.Application.Tests.CasosDeUsoReservaTests.Cancelar_CuandoEsOtroSocio_ConservaLaReservaSinGuardarNiAvisar — Passed
- SaltoNorte.Application.Tests.CasosDeUsoReservaTests.ConfirmarPago_GuardaLaReservaAntesDePublicarLaConfirmacion — Passed
- SaltoNorte.Application.Tests.CasosDeUsoReservaTests.ConfirmarPago_SiFallaElGuardado_NoPublicaElEvento — Passed
- SaltoNorte.Domain.Tests.DisponibilidadTests.ConsultarAlFinalDelTurno_DejaReservarElTurnoSiguiente — Passed
- SaltoNorte.Domain.Tests.DisponibilidadTests.ReservarCanchaCompleta_BloqueaAmbasMitades — Passed
- SaltoNorte.Domain.Tests.DisponibilidadTests.ReservarUnaMitad_BloqueaLaCanchaCompletaYDejaLibreLaOtraMitad — Passed
- SaltoNorte.Domain.Tests.MejorPromocionTests.Calcular_ConDosPromocionesAplicables_UsaElMayorDescuento(invertirOrden: False) — Passed
- SaltoNorte.Domain.Tests.MejorPromocionTests.Calcular_ConDosPromocionesAplicables_UsaElMayorDescuento(invertirOrden: True) — Passed
- SaltoNorte.Domain.Tests.ReservaTests.Cancelar_ReservaConfirmada_ReintegraSegunLaAnticipacion(segundosDespuesDelLimite: 0, reintegroEsperado: 1000, netoEsperado: 0) — Passed
- SaltoNorte.Domain.Tests.ReservaTests.Cancelar_ReservaConfirmada_ReintegraSegunLaAnticipacion(segundosDespuesDelLimite: 1, reintegroEsperado: 600, netoEsperado: 400) — Passed
- SaltoNorte.Domain.Tests.ReservaTests.Cancelar_ReservaPendiente_CancelaSinCobroNiReintegro — Passed
- SaltoNorte.Domain.Tests.ReservaTests.ConfirmarPago_AlCumplirse30Minutos_VenceLaReservaSinCobrar — Passed
- SaltoNorte.Domain.Tests.ReservaTests.ConfirmarPago_AntesDeLos30Minutos_ConfirmaYCobra — Passed
- SaltoNorte.Infrastructure.Tests.AltaReservaConcurrenteTests.Crear_DosSociosEnLaMismaFranja_PersisteUnaSolaReserva — Passed
- SaltoNorte.Infrastructure.Tests.RepositorioReservasTests.GuardarCambios_PersisteLaConfirmacionYElImporteCobrado — Passed

## Alcance

La prueba de concurrencia usa dos contextos y SQL Server local. Las dos variantes de promociones cambian el orden de las reglas. Las pruebas HTTP de login, permisos y generación de correos realizadas durante el desarrollo no forman parte de esta medición.

## Reproducir

~~~powershell
dotnet test .\SaltoNorte.slnx --no-restore --collect "XPlat Code Coverage" --logger trx --results-directory .\TestResults\PromocionesYConcurrencia
~~~
