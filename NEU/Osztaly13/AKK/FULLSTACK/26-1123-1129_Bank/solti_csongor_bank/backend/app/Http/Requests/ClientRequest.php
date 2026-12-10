<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

// used by both store and update
class ClientRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    public function rules(): array
    {
        return [
            'name' => ['required', 'string', 'max:50'],
            'birth_date' => ['required', 'date_format:Y-m-d'],
            'birth_place' => ['required', 'string', 'max:50'],
            'ssn_last_4_digits' => ['required', 'string', 'size:4'],
        ];
    }
}
