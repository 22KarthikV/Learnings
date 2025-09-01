import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { Category } from '../../../core/models/category.model';
import { CategoryService } from '../../../core/services/category.service';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-category-form',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './category-form.component.html',
  styleUrl: './category-form.component.css'
})
export class CategoryFormComponent implements OnInit {
  category: Category = {
    id: '',
    name: '',
    icon: '',
    isDefault: false
  };
  isEditMode = false;

  constructor(
    private categoryService: CategoryService,
    private route: ActivatedRoute,
    private router: Router
  ) {}

  ngOnInit() {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.isEditMode = true;
      this.loadCategory(id);
    }
  }

  loadCategory(id: string) {
    this.categoryService.getCategory(id).subscribe({
      next: (category) => this.category = category,
      error: (error) => console.error('Error loading category', error)
    });
  }

  onSubmit() {
    if (this.isEditMode) {
      this.categoryService.updateCategory(this.category.id, this.category).subscribe({
        next: () => this.router.navigate(['/categories']),
        error: (error) => console.error('Error updating category', error)
      });
    } else {
      this.categoryService.createCategory(this.category).subscribe({
        next: () => this.router.navigate(['/categories']),
        error: (error) => console.error('Error creating category', error)
      });
    }
  }

  cancel() {
    this.router.navigate(['/categories']);
  }
}
