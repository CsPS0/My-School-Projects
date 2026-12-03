<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

class BrandRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    public function rules(): array
    {
        return [
            'name' => ['required', 'string', 'max:80'],
            'slug' => ['required', 'string', 'max:80'],
            'image' => ['required', 'string', 'max:255'],
            'since' => ['required', 'integer'],
            'country' => ['required', 'string', 'max:25'],
        ];
    }
}
