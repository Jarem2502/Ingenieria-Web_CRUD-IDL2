import { ChangeDetectionStrategy, Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms'; 
import { PersonaService } from '../../../services/persona/persona.service';
import { PersonaDto } from '../../../models/persona/PersonaDto.model';
import { MantenimientoPersonaEditarComponent } from '../mantenimiento-persona-editar/mantenimiento-persona-editar.component';
import { PersonTipoDocumentoServices } from '../../../services/personTipoDocumento/person-tipo-documento.service';
import { PersonaTipoDocumentoDto } from '../../../models/persona/PersonaTipoDocumentoDto.model';
import { SignoZodiacalService } from '../../../services/signo-zodiacal/signo-zodiacal.service';
import { SignoZodiacalDto } from '../../../models/persona/SignoZodiacalDto.model';

@Component({
  selector: 'app-mantenimiento-persona-list',
  imports: [MantenimientoPersonaEditarComponent, FormsModule],
  templateUrl: './mantenimiento-persona-list.component.html',
  styleUrls: ['./mantenimiento-persona-list.component.css'],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MantenimientoPersonaListComponent implements OnInit {

  _personaService = inject(PersonaService);
  _personaTipoDocumentoService = inject(PersonTipoDocumentoServices);
  _signoZodiacalService = inject(SignoZodiacalService); 

  // Variables para el filtro
  todasLasPersonas: PersonaDto[] = [];
  filtroNombre: string = '';
  filtroApellidoPaterno: string = '';

  personas = signal<PersonaDto[]>([]);
  tiposDocumentos: PersonaTipoDocumentoDto[] = [];
  signosZodiacales = signal<SignoZodiacalDto[]>([]); 

  mostrarModal = false;
  modoEdicion: 'crear' | 'editar' = 'crear';
  personaSeleccionada: PersonaDto | null = null;

  constructor() { }

  ngOnInit() {
    this.getAllPersonas();
    this.getTipoDocumento();
    this.getSignosZodiacales();
  }

  getTipoDocumento() {
    this._personaTipoDocumentoService.getAll().subscribe({
      next: (data) => { this.tiposDocumentos = data; },
      error: (err) => { console.log("ocurrio un error", err); },
    });
  }

  getSignosZodiacales() {
    this._signoZodiacalService.getAll().subscribe({
      next: (data) => { this.signosZodiacales.set(data); },
      error: (err) => { console.log("Error al cargar signos", err); }
    });
  }

  // Traductor de Documento
  getDescTipoDoc(idTipo: number | null | undefined): string {
    if (!idTipo) return '---';
    const tipo = this.tiposDocumentos.find(t => t.id === idTipo);
    return tipo ? tipo.descripcion : '---';
  }

  // Traductor de Signos
  getNombreSigno(idSigno: number | null | undefined): string {
    if (!idSigno) return '---';
    const signo = this.signosZodiacales().find(s => s.id === idSigno);
    return signo ? signo.nombre : '---';
  }

  getAllPersonas() {
    this._personaService.getAll().subscribe({
      next: (data) => {
        this.todasLasPersonas = data; 
        this.personas.set(data);
      },
      error: (err) => { console.log("ocurrio un error", err); }
    });
  }

  // --- LÓGICA DEL BUSCADOR ---
  buscar(): void {
    const nombreBusqueda = this.filtroNombre.toLowerCase().trim();
    const apellidoBusqueda = this.filtroApellidoPaterno.toLowerCase().trim();

    const resultado = this.todasLasPersonas.filter(p => {
      const coincideNombre = p.nombres?.toLowerCase().includes(nombreBusqueda) ?? false;
      const coincideApellido = p.apellidoPaterno?.toLowerCase().includes(apellidoBusqueda) ?? false;

      return (nombreBusqueda === '' || coincideNombre) &&
             (apellidoBusqueda === '' || coincideApellido);
    });

    this.personas.set(resultado);
  }

  limpiar(): void {
    this.filtroNombre = '';
    this.filtroApellidoPaterno = '';
    this.personas.set(this.todasLasPersonas);
  }
  // ---------------------------

  abrirAgregar(): void {
    this.modoEdicion = 'crear';
    this.personaSeleccionada = null;
    this.mostrarModal = true;
  }

  abrirEditar(persona: PersonaDto): void {
    this.modoEdicion = 'editar';
    this.personaSeleccionada = { ...persona };
    this.mostrarModal = true;
  }

  cerrarModal(): void {
    this.mostrarModal = false;
    this.personaSeleccionada = null;
  }

  onGuardado(): void {
    this.cerrarModal();
    this.getAllPersonas();
  }

  eliminarPersona(persona: PersonaDto): void {
    const confirmado = window.confirm(`¿Está seguro de eliminar a ${persona.nombres ?? ''}?`);
    if (!confirmado) return;

    this._personaService.delete(persona.id).subscribe({
      next: () => { this.getAllPersonas(); },
      error: (err) => { console.log('ocurrio un error al eliminar', err); },
    });
  }
}