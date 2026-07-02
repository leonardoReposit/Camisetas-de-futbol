import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-logo',
  standalone: true,
  templateUrl: './logo.html',
  styleUrls: ['./logo.css'],
})
export class LogoComponent {
  @Input() size: number = 60;
}
