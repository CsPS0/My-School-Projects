<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

class TeaRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    public function rules(): array
    {
        return [
            'brand_id' => ['required', 'integer', 'min:1', 'exists:brands,id'],
            'name' => ['required', 'string', 'max:87'],
            'range' => ['required', 'string', 'max:5'],
            'format' => ['nullable', 'string', 'max:7'],
            'qty' => ['required', 'integer', 'min:1'],
            'unit' => ['required', 'string', 'max:4'],
            'price' => ['required', 'string', 'max:5'],
        ];
    }
}
