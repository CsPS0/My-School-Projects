<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

// used by both store and update
class AccountRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    public function rules(): array
    {
        return [
            'type' => ['required', 'string', 'in:checking,traditional savings,family savings'],
            'name' => ['nullable', 'string', 'max:25'],
            'client_id' => ['required', 'integer', 'exists:clients,id'],
        ];
    }
}
