import {
  ChangeDetectionStrategy,
  Component,
  effect,
  inject,
  input,
  output,
} from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { PersonaDto } from '../../../models/persona/PersonaDto.model';
import { PersonaService } from '../../../services/persona/persona.service';
import { PersonaTipoDocumentoDto } from '../../../models/persona/PersonaTipoDocumentoDto.model';
import { SignoZodiacalDto } from '../../../models/persona/SignoZodiacalDto.model';

@Component({
  selector: 'app-mantenimiento-persona-editar',
  imports: [ReactiveFormsModule], // <-- Aquí quitamos el JsonPipe
  templateUrl: './mantenimiento-persona-editar.component.html',
  styleUrls: ['./mantenimiento-persona-editar.component.css'],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MantenimientoPersonaEditarComponent {

  persona = input<PersonaDto | null>(null);
  tiposDocumentos = input<PersonaTipoDocumentoDto[] | null>(null);
  
  // Recibimos la lista de signos
  signosZodiacales = input<SignoZodiacalDto[]>([]); 
  
  modo = input<'crear' | 'editar'>('crear');

  cancelado = output<void>();
  guardado = output<void>();

  private readonly personaService = inject(PersonaService);
  private readonly formBuilder = inject(FormBuilder);

  readonly form = this.formBuilder.group({
    nombres: ['', [Validators.required]],
    idTipoDocumento: [0, [Validators.required]],
    apellidoPaterno: ['', [Validators.required]],
    apellidoMaterno: [''],
    direccion: [''],
    telefono: [''],
    // CAMPOS ASTROLÓGICOS
    idSignoZodiacal: [null as number | null],
    nombrePareja: [''],
    idSignoPareja: [null as number | null]
  });

  cargando = false;

  constructor() {
    effect(() => {
      const persona = this.persona();

      this.form.reset({
        nombres: persona?.nombres ?? '',
        apellidoPaterno: persona?.apellidoPaterno ?? '',
        apellidoMaterno: persona?.apellidoMaterno ?? '',
        direccion: persona?.direccion ?? '',
        telefono: persona?.telefono ?? '',
        idTipoDocumento: persona?.idTipoDocumento,
        // Seteamos los valores nuevos si existen
        idSignoZodiacal: persona?.idSignoZodiacal ?? null,
        nombrePareja: persona?.nombrePareja ?? '',
        idSignoPareja: persona?.idSignoPareja ?? null
      });
    });
  }

  onCancelar(): void {
    this.cancelado.emit();
  }

  onGuardar(): void {
    this.form.markAllAsTouched();
    if (this.form.invalid || this.cargando) {
      return;
    }

    this.cargando = true;

    const valores = this.form.getRawValue();
    const actual = this.persona();
    const nowIso = new Date().toISOString();
    
    const payload: PersonaDto = {
      id: actual?.id ?? 0,
      idTipoDocumento: valores?.idTipoDocumento ? Number(valores.idTipoDocumento) : 0,
      nombres: valores.nombres,
      apellidoPaterno: valores.apellidoPaterno,
      apellidoMaterno: valores.apellidoMaterno,
      direccion: valores.direccion,
      telefono: valores.telefono,
      userCreate: actual?.userCreate ?? 0,
      userUpdate: actual?.userUpdate ?? 0,
      dateCreated: actual?.dateCreated ?? nowIso,
      dateUpdate: nowIso,
      // NUEVOS CAMPOS AL PAYLOAD
      idSignoZodiacal: valores.idSignoZodiacal ? Number(valores.idSignoZodiacal) : null,
      nombrePareja: valores.nombrePareja,
      idSignoPareja: valores.idSignoPareja ? Number(valores.idSignoPareja) : null,
      porcentajeCompatibilidad: actual?.porcentajeCompatibilidad ?? null
    };

    const request$ = this.modo() === 'editar' && payload.id > 0
      ? this.personaService.update(payload.id, payload)
      : this.personaService.create(payload);

    request$.subscribe({
      next: () => {
        this.guardado.emit();
      },
      error: (error) => {
        console.error('Error al guardar persona', error);
        this.cargando = false;
      },
      complete: () => {
        this.cargando = false;
      },
    });
  }
}